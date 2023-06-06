using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS;
using BUSINESS.DAL;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using Infragistics.Web.UI.GridControls;
using Infragistics.Web.UI.ListControls;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ATI.Loyalty.WebApp.UserControls;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.Doorman.DAL;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Filter.Group;
using BUSINESS.Interfaces;
using ATI.Loyalty.Models.Constants;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ViewTourDetails : BasePage
    {

        #region private constants
        /// <summary>
        /// The arrived
        /// </summary>
        private const string ARRIVED = "A";
        /// <summary>
        /// The authorization
        /// </summary>
        private const string AUTHORIZATION = "AUTHORIZATION";
        /// <summary>
        /// The remove player identifier
        /// </summary>
        private const string REMOVE_PLAYER_ID = "RemovePlayerId";
        /// <summary>
        /// The enter your password
        /// </summary>
        private const string ENTER_YOUR_PASSWORD = "Enter Your Password";
        /// <summary>
        /// The select a reason
        /// </summary>
        private const string SELECT_A_REASON = "Select a Reason";
        /// <summary>
        /// The enter your comment
        /// </summary>
        private const string ENTER_YOUR_COMMENT = "Enter Your Comment";
        private const string USER_SESSION_DATA = "UserSessionData";
        public const string LOGIN_PROPERTIES = "LoginProperties";

        #endregion

        #region Private Variables
        private TourManager _tourManager = new TourManager();
        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo _objSessionInfo;
        /// <summary>
        /// The group permission
        /// </summary>
        private GroupPermissionInfo groupPermission = null;
        /// <summary>
        /// The tour identifier
        /// </summary>
        private long _tourId = -1;
        /// <summary>
        /// tour start date
        /// </summary>
        private string _tourStartdate
        {
            get => (ViewState["TourStartDate"] != null) ? (string)ViewState["TourStartDate"] : null;
            set => ViewState["TourStartDate"] = value;
        }
        /// <summary>
        /// tour end date
        /// </summary>
        private string _tourEndDate
        {
            get => (ViewState["TourEndDate"] != null) ? (string)ViewState["TourEndDate"] : null;
            set => ViewState["TourEndDate"] = value;
        }

        /// <summary>
        /// The schedule tour dal
        /// </summary>
        private ScheduledTourDAL _scheduleTourDal = null;
        /// <summary>
        /// The tiered commission dal
        /// </summary>
        private TierCommissionTypeDAL _tieredCommissionDal = null;
        /// <summary>
        /// The letter template dal
        /// </summary>
        private LetterTemplateDAL _letterTemplateDAL = null;
        /// <summary>
        /// The tour
        /// </summary>
        private Tour _tour = null;
        /// <summary>
        /// The one
        /// </summary>
        UC_X_OverrideType one;
        /// <summary>
        /// The session identifier
        /// </summary>
        long SessionId = 0;
        /// <summary>
        /// The dal
        /// </summary>
        OverrideDAL dal = new OverrideDAL();

        /// <summary>
        /// The object logo dal
        /// </summary>
        private readonly LogoDAL _objLogoDAL = new LogoDAL();
        /// <summary>
        /// The object letter template dal
        /// </summary>
        private readonly LetterTemplateDAL _objLetterTemplateDAL = new LetterTemplateDAL();
        /// <summary>
        /// The object tokens
        /// </summary>
        private List<LetterTemplateToken> _objTokens;
        /// <summary>
        /// The object logos
        /// </summary>
        private List<Logo> _objLogos;
        #endregion

        #region Constants
        /// <summary>
        /// The per customer
        /// </summary>
        private const string Per_Customer = "Per Customer";
        /// <summary>
        /// The customer spend
        /// </summary>
        private const string Customer_Spend = "Customer Spend";
        /// <summary>
        /// The per bus
        /// </summary>
        private const string Per_Bus = "Per Bus";
        /// <summary>
        /// The tiered strategy
        /// </summary>
        private const string Tiered_Strategy = "Tiered Strategy";
        private const string Days = "Day(s)";
        private const string Hours = "Hour(s)";
        private const string LOGIN_REDIRECT = "~/Login.aspx";

        #endregion

        #region Enums
        /// <summary>
        /// 
        /// </summary>
        private enum CommissionStrategy
        {
            /// <summary>
            /// The per customer
            /// </summary>
            PerCustomer = 'C',
            /// <summary>
            /// The customer spend
            /// </summary>
            CustomerSpend = 'S',
            /// <summary>
            /// The per bus
            /// </summary>
            PerBus = 'B',
            /// <summary>
            /// The tiered strategy
            /// </summary>
            TieredStrategy = 'T'
        }
        #endregion

        private List<BucketViewInfo> BucketViewCollection => BucketApiHandler.ApiAccess.GetAllBucketViews();

        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();

        private long SessionUserId => Convert.ToInt64(Session["LoginUserId"]);

        private int ADUserGroupId => GetADGroupsId();

        #region Protected Methods/Events
        /// <summary>
        /// Handles the Click event of the btnPopupOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (statusCmbBox.SelectedValue == ARRIVED)
                    one = dal.GetUC_X_OverrideTypeList(30029)[0];
                else
                    one = dal.GetUC_X_OverrideTypeList(30028)[0];

                if (one.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                {
                    lblAuthError.Text = ENTER_YOUR_PASSWORD;
                    HideProgressBar();
                }
                else if (one.RequireReason && ddlReason.SelectedIndex == -1)
                {
                    lblAuthError.Text = SELECT_A_REASON;
                    HideProgressBar();
                }
                else if (one.RequireComment && TxtAuthComment.Text == string.Empty)
                {
                    lblAuthError.Text = ENTER_YOUR_COMMENT;
                    HideProgressBar();
                }

                else //all values available..proceed with login
                {
                    if (one.RequirePassword || TxtAuthorisationPwd.Text != string.Empty)
                    {
                        GetUsers();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp();", true);
                        RemovePlayerFromManifest(ViewState[REMOVE_PLAYER_ID].ToString());
                        HideProgressBar();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPopupOK_Click", "ViewTourDetails.aspx.cs", ex.Message);
                HideProgressBar();
            }
        }

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ScriptMgreditClickKey"), Localize("ScriptMgreditClickFun"), true);

            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            else
                Response.Redirect("Login.aspx", true);

            _objSessionInfo = new SessionInfo();

            if (!string.IsNullOrEmpty(Convert.ToString(Session["TourId_View"])))
            {
                string tourId = Session["TourId_View"].ToString();
                long.TryParse(tourId, out _tourId);
            }


            if (!IsPostBack)
            {
                if (groupPermission != null)
                {
                    btnEdit.Visible = groupPermission.TM_EDITTOUR;
                    btnExportExcel.Visible = groupPermission.TM_MANIFESTLISTREPORT;
                    btnExportPDF.Visible = groupPermission.TM_MANIFESTLISTREPORT;
                }

                InitializePage();
                PopulateOffer();
                PopulateBucketAward();
                PopulateCompItems();
                BindOffer();
                HideProgressBar();
            }
            if (Session["Selected_Tour_Player"] != null)
            {
                PopulateImportedData();
            }
        }

        /// <summary>
        /// Hides the progress bar.
        /// </summary>
        private void HideProgressBar()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ScriptMgrhideProgressBarKey"), Localize("ScriptMgrhideProgressBarFun"), true);
        }

        /// <summary>
        /// Shows the progress bar.
        /// </summary>
        private void ShowProgressBar()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ScriptMgrshowProgressBarKey"), Localize("ScriptMgrshowProgressBarFun"), true);
        }

        /// <summary>
        /// Handles the Click event of the btnPopupCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp();", true);
        }
        /// <summary>
        /// Handles the Click event of the btnPrint control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (_objTokens == null) _objTokens = _objLetterTemplateDAL.GetLetterTemplateToken();
            if (_objLogos == null) _objLogos = _objLogoDAL.GetLogo(new Logo() { Active = true });
            var result = _objLetterTemplateDAL.GetLetterTemplate(new LetterTemplate { ID = Convert.ToInt64(letterTmpltCmbBox.SelectedValue) }).SingleOrDefault();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ScriptMgrhideProgressBarKey"), Localize("ScriptMgrhideProgressBarFun"), true);
            if (result != null)
            {
                string letter = ReplaceLetterTemplateTokens(result.Letter);
                string letterTemplate = DB2Html(letter);
                string formatedScript = Html2DB(letterTemplate, false, true, true);
                if (formatedScript.Contains("\r")) formatedScript = formatedScript.Replace("\r", Localize("SingleSpace"));
                if (formatedScript.Contains("\n")) formatedScript = formatedScript.Replace("\n", Localize("NewLine"));
                if (formatedScript.Contains("\t")) formatedScript = formatedScript.Replace("\t", Localize("SingleSpace"));
                if (SafeJS(formatedScript))
                {
                    string scriptShow = string.Format("PopupPrint('{0}')", "<html><head><title>Print</title></head><body>" + formatedScript + "</body></html>");
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "scriptShow", scriptShow, true);
                }
            }
        }

        /// <summary>
        /// Updates the night.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void UpdateNight(object sender, EventArgs e)
        {
            SetDatesMinMaxValue();
            int result = GetNumberOfNights();
            lblNoOfNightValue.Text = result.ToString();
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "editClick", "editClick();", true);
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "editClick", "editClick();", true);

            if (IsStartTimeEmpty())
            {
                ValidationError(false, Localize("lblArrivalTimeMsg"));
                return;
            }

            if (IsENdTimeEmpty())
            {
                ValidationError(false, Localize("lblDepTimeMsg"));
                return;
            }

            bool isStatusCmbValid = IsStatusCmbBoxValueValid();
            if (isStatusCmbValid == false)
            {
                //lblTourDetails.Visible = true;
                //lblTourDetails.Text = "Status cannot be set to Arrived or Departed for the provided Arrival and Depart Time";
                return;
            }

            if (!IsStartDateEndDateValid())
            {
                ValidationError(false, Localize("lblEndStartDateMsg"));
                return;
            }

            ValidationError(true, string.Empty);
            changeUIAfterSaveOrCancel();

            Tour updatedTour = GetUpdatedTourDetails();
            _scheduleTourDal = new ScheduledTourDAL();
            _scheduleTourDal.UpdateTourDetails(updatedTour);

            InitializePage();
            PopulateOffer();
            PopulateBucketAward();
            PopulateCompItems();
            RefreshGridView();
        }

        /// <summary>
        /// Handles the Click event of the btnStatusArrivedOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnStatusArrivedOk_Click(object sender, EventArgs e)
        {
            try
            {
                SessionInfo sessionInfo = null;
                if (Session["UserSessionData"] != null)
                {
                    sessionInfo = (SessionInfo)Session["UserSessionData"];
                    if (SaveTourDetails())
                    {
                        long issuancePropertyId = Convert.ToInt64(Session["DefaultProp"]);
                        long restrictedPropertyId = Convert.ToInt64(lblPropertyID.Text);
                        int.TryParse(DdlBucket.SelectedValue, out int bucketViewId);
                        long.TryParse(hdnCompItemId.Value, out long compItemId);
                        string userIpAddress = Request.UserHostAddress;

                        long tourId = Convert.ToInt64(lblConfirmationValue.Text);
                        bool isAnyException = false;
                        if (_tourManager.MarkTourAsArrived(tourId, sessionInfo.LoginName, restrictedPropertyId, issuancePropertyId, issuancePropertyId, bucketViewId, BucketInfoCollection, compItemId, ADUserGroupId, userIpAddress, null, SessionUserId, ref isAnyException, groupPermission.DAPOVERRIDE, adUserGroupIds: GetADGroupsIds(), hasDapOverridePermission: groupPermission.DAPOVERRIDE, hasPrivateOfferPermission: groupPermission.VIEWASSIGNPLAYERPRIVATEOFFER, hasPrivateAwardPermission: groupPermission.VIEWASSIGNPRIVATEAWARD))
                        {
                            InitializePage();
                            changeUIAfterSaveOrCancel();
                        }
                        if (isAnyException)
                        {
                            string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), Globalize(GlobalResourceKeys.GENERIC_ERROR));
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), Globalize(GlobalResourceKeys.ALERT_KEY), method, true);
                        }
                    }
                    LoadStatuses();
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divUpdateStatusPopup');", true);
                }
                else
                {
                    Response.Redirect(LOGIN_REDIRECT, false);
                    return;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the PageIndexChanged event of the wdgPlayerDetails control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PagingEventArgs"/> instance containing the event data.</param>
        protected void wdgPlayerDetails_PageIndexChanged(object sender, PagingEventArgs e)
        {

            Tour tour = FetchTourDetailsById(_tourId);
            if (tour.TourPlayerDetailsList != null && tour.TourPlayerDetailsList.Count > 0)
            {
                grdTourDetail.DataSource = tour.TourPlayerDetailsList;
                grdTourDetail.DataBind();
            }

        }

        /// <summary>
        /// Handles the Click event of the btnStatusArrivedCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnStatusArrivedCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divUpdateStatusPopup');", true);
            if (Session["TourStatus"] != null)
                statusCmbBox.SelectedValue = Session["TourStatus"].ToString();
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //Reload the Tour Details on Cancel Click.
            lblTourDetails.Visible = false;
            lblTourDetails.Text = "";
            InitializePage();
            PopulateOffer();
            PopulateBucketAward();
            PopulateCompItems();
            changeUIAfterSaveOrCancel();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ScriptMgrhideProgressBarKey"), Localize("ScriptMgrhideProgressBarFun"), true);
        }


        /// <summary>
        /// Handles the Click event of the btnEdit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            changeUIAfterEditClick();
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "editClicked", "editClicked();", true);
        }

        /// <summary>
        /// Handles the Click event of the btnClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClose_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), Localize("ScriptMgrCloseKey"), Localize("ScriptMgrCloseFun"), true);
        }

        /// <summary>
        /// Does the authentication.
        /// </summary>
        /// <param name="StatusValue">The status value.</param>
        public void DoAuthentication(string StatusValue)
        {
            if (StatusValue == ARRIVED)
                one = dal.GetUC_X_OverrideTypeList(30029)[0];
            else
                one = dal.GetUC_X_OverrideTypeList(30028)[0];

            ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ScriptMgrhideProgressBarKey"), Localize("ScriptMgrhideProgressBarFun"), true);
            if (one.ShowPassword || one.ShowComment || one.ShowReason)
            {
                ValidatePasswordPanel.Visible = one.ShowPassword;
                ValidateReasonPanel.Visible = one.ShowReason;
                ValidateCommentPanel.Visible = one.ShowComment;
                PasswordRequired.Visible = one.RequirePassword;
                ReasonRequired.Visible = one.RequireReason;
                CommentRequired.Visible = one.RequireComment;

                TxtAuthComment.Text = "";
                TxtAuthorisationPwd.Text = "";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthenticationPopup", "AuthenticationPopup('Authorization');", true);
                pnlPopupMessage.Visible = false;
                pnlPopupValidation.Visible = true;
            }
            else
            {
                RemovePlayerFromManifest(ViewState[REMOVE_PLAYER_ID].ToString());
            }
        }

        /// <summary>
        /// Checks the permission to remove.
        /// </summary>
        private void CheckPermissionToRemove()
        {

            if (ViewState["AuthenticationDone"] == null || ViewState["AuthenticationDone"].ToString() != Localize("TrueTxt"))
            {
                if (statusCmbBox.SelectedValue == "A" || statusCmbBox.SelectedValue == "D")
                {
                    if (groupPermission.TM_OVERRIDEREMOVEPATRON)
                    {
                        ViewState["AuthenticationDone"] = "true";
                        ViewState["RemoveClick"] = "true";
                        //popup for authentication
                        DoAuthentication(statusCmbBox.SelectedValue);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchNotificationPopUp", "LaunchNotificationPopUp('Notification');", true);
                    }
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnRemove control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRemove_Click(object sender, EventArgs e)
        {
            string playerId = string.Empty;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            if (item != null)
            {
                Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
                playerId = gridRecord.DataKey.Count() > 0 ? gridRecord.DataKey[0].ToString() : string.Empty;
            }

            if (statusCmbBox.SelectedValue == "A" || statusCmbBox.SelectedValue == "D")
            {
                if (groupPermission.TM_OVERRIDEREMOVEPATRON)
                {
                    ViewState["RemoveClick"] = "true";
                    ViewState["RemovePlayerId"] = playerId;
                    DoAuthentication(statusCmbBox.SelectedValue);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchNotificationPopUp", "LaunchNotificationPopUp('Notification');", true);
                }
            }
            else
            {
                RemovePlayerFromManifest(playerId);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ScriptMgrhideProgressBarKey"), Localize("ScriptMgrhideProgressBarFun"), true);
            }
        }

        /// <summary>
        /// Removes the player from manifest.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        private void RemovePlayerFromManifest(string playerId)
        {
            if (!string.IsNullOrWhiteSpace(playerId))
            {
                _scheduleTourDal = new ScheduledTourDAL();
                bool isRemoved = _scheduleTourDal.RemovePlayerFromManifest(_tourId, playerId);
                if (isRemoved)
                {
                    //Update the Grid View.
                    Tour tour = FetchTourDetailsById(_tourId);

                    if (tour != null && tour.TourPlayerDetailsList != null && tour.TourPlayerDetailsList.Count > 0)
                    {
                        grdTourDetail.ClearDataSource();
                        grdTourDetail.DataSource = tour.TourPlayerDetailsList;
                        grdTourDetail.DataBind();
                    }
                    else
                    {
                        grdTourDetail.ClearDataSource();
                        grdTourDetail.DataSource = new DataTable();
                        grdTourDetail.DataBind();
                    }
                }
            }
        }


        /// <summary>
        /// Handles the Click event of the btnExportPDF control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            DataSet ds = CreateDataTables();
            ExportToPdf(ds);
        }

        /// <summary>
        /// Handles the DataFiltering event of the wdgPlayerDetails control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilteringEventArgs"/> instance containing the event data.</param>
        protected void wdgPlayerDetails_DataFiltering(object sender, FilteringEventArgs e)
        {
            Tour tour = FetchTourDetailsById(_tourId);
            if (tour != null && tour.TourPlayerDetailsList != null && tour.TourPlayerDetailsList.Count > 0)
            {
                grdTourDetail.ClearDataSource();
                grdTourDetail.DataSource = tour.TourPlayerDetailsList;
                grdTourDetail.DataBind();
            }
            else
            {
                grdTourDetail.ClearDataSource();
                grdTourDetail.DataSource = null;
                grdTourDetail.DataBind();
            }
        }
        /// <summary>
        /// Binds the offer.
        /// </summary>
        private void BindOffer()
        {
            try
            {
                DataSet dsOffer = _scheduleTourDal.GetRemoveManifestReason();

                if (dsOffer != null && dsOffer.Tables[0].Rows.Count > 0)
                {
                    ddlReason.DataSource = dsOffer;
                    ddlReason.DataBind();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindReason", "DashBoardOffer", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnImport control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnImport_Click(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Cancel", "Cancel();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('BROWSE');", true);
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ScriptMgrCallPopUpKey"), Localize("ScriptMgrCallPopUpFun"), true);
        }

        /// <summary>
        /// Handles the Click event of the btnClear control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClear_Click(object sender, EventArgs e)
        {
            if (statusCmbBox.SelectedValue == "A" || statusCmbBox.SelectedValue == "D")
            {
                if (groupPermission.TM_OVERRIDEREMOVEPATRON)
                {
                    ViewState["ClearClick"] = Localize("TrueTxt");
                    DoAuthentication(statusCmbBox.SelectedValue);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchNotificationPopUp", "LaunchNotificationPopUp('Notification');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchRemovePlayerPopUp", "LaunchRemovePlayerPopUp('Notification');", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnOkay control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOkay_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp();", true);
        }



        /// <summary>
        /// Handles the Click event of the btnConfirmRemovePlayer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnConfirmRemovePlayer_Click(object sender, EventArgs e)
        {
            //Show Progress Bar
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CloseRemovePlayerPopup", "CloseRemovePlayerPopup();", true);
            if (ViewState["ClearClick"] != null && ViewState["ClearClick"].ToString().Equals(Localize("TrueTxt"), StringComparison.InvariantCultureIgnoreCase))
            {
                try
                {
                    var playerDetails = new ScheduledTourDAL().GetPlayerDetailsByTourID(Convert.ToInt64(lblConfirmationValue.Text), null);
                    if (playerDetails != null)
                    {
                        SessionInfo objSessionInfo = new SessionInfo();
                        objSessionInfo = (SessionInfo)Session["UserSessionData"];
                        foreach (var playerDetail in playerDetails)
                        {
                            FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text, null, objSessionInfo.LoginName, null, null, playerDetail.PlayerID, Convert.ToInt64(HttpContext.Current.Session["DefaultProp"]), OverRideType.RemoveManifest, objSessionInfo.LoginName, playerDetail.PlayerID, !string.IsNullOrEmpty(ddlReason.SelectedValue) ? Convert.ToInt64(ddlReason.SelectedValue) : 0, null);
                        }
                    }
                }
                finally
                {
                    ViewState["ClearClick"] = null;
                }
            }
            RemoveAllPlayers();
            //Hide Progress Bar
            HideProgressBar();
        }

        /// <summary>
        /// Handles the Click event of the btnCancelRemovePlayer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelRemovePlayer_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divRemovePlayersPopup');", true);
        }

        /// <summary>
        /// Handles the Click event of the btnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('ADD');", true);
        }

        /// <summary>
        /// Handles the Click event of the btnChangeCommission control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnChangeCommission_Click(object sender, EventArgs e)
        {
            _tieredCommissionDal = new TierCommissionTypeDAL();
            DataSet dsTieredCommissionTypes = _tieredCommissionDal.GetAllTieredCommissionType(null, true);
            if (dsTieredCommissionTypes != null && dsTieredCommissionTypes.Tables != null && dsTieredCommissionTypes.Tables.Count > 0)
            {
                ddlTieredStrategy.DataSource = dsTieredCommissionTypes.Tables[0];
                ddlTieredStrategy.DataTextField = "Name";
                ddlTieredStrategy.DataValueField = "ID";
                ddlTieredStrategy.DataBind();
            }

            if (!string.IsNullOrEmpty(lblTieredID.Text) && Convert.ToInt64(lblTieredID.Text) > 0)
                ddlTieredStrategy.SelectedValue = lblTieredID.Text;


            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchCommisionStartegyPopUp", "LaunchCommisionStartegyPopUp('Commission Startegy');", true);
        }

        /// <summary>
        /// Handles the Click event of the btnCancelOffer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelOffer_Click(object sender, EventArgs e)
        {
            ddlComp.BorderColor = System.Drawing.Color.WhiteSmoke;
            wddOffer.BorderColor = System.Drawing.Color.WhiteSmoke;
            ddlBucketAwards.BorderColor = System.Drawing.Color.WhiteSmoke;
            txtPromoAmount.BorderColor = System.Drawing.Color.WhiteSmoke;
            txtExpiry.BorderColor = System.Drawing.Color.WhiteSmoke;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divEditOfferPopup');", true);
        }

        /// <summary>
        /// Handles the Click event of the btnChangeOffer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnChangeOffer_Click(object sender, EventArgs e)
        {
            chkOffer.Checked = false;
            chkComp.Checked = false;
            chkBucketAward.Checked = false;

            AgreementsDAL dal = new AgreementsDAL();
            AgreementOffers offers = dal.GetAgreementOffer(Convert.ToInt64(lblConfirmationValue.Text));
            if (offers != null)
            {
                if (offers.OfferTypeComp && offers.OfferTypeCompId.ToString() != "0")
                {
                    chkComp.Checked = true;
                    ddlComp.Enabled = true;
                    ddlComp.SelectedValue = offers.OfferTypeCompId.ToString();
                }

                if (offers.OfferTypeOffer && offers.OfferTypeOfferIds != null && offers.OfferTypeOfferIds.Count > 0)
                {
                    chkOffer.Checked = true;
                    wddOffer.Enabled = true;
                    foreach (var item in wddOffer.Items)
                    {
                        if (offers.OfferTypeOfferIds.Any(x => x == Convert.ToInt64(((DropDownItem)item).Value)))
                            ((DropDownItem)item).Selected = true;
                    }
                }

                if (offers.OfferTypeBucket && offers.OfferTypeBucketId.ToString() != "0")
                {
                    chkBucketAward.Checked = true;
                    ddlBucketAwards.Enabled = true;

                    //restricted the pre-selction of an award which is no longer available or expired 
                    if (ddlBucketAwards.Items.FindByValue(offers.OfferTypeBucketId.ToString()) != null)
                        ddlBucketAwards.SelectedValue = offers.OfferTypeBucketId.ToString();
                }

                if (offers.OfferTypePromo && offers.PromoAmount > 0)
                {
                    chkPromoAmount.Checked = true;
                    txtPromoAmount.Enabled = true;
                    txtExpiry.Enabled = true;

                    txtPromoAmount.Text = Convert.ToString(offers.PromoAmount);
                    txtExpiry.Text = offers.PromoExpiryDays > 0 ? Convert.ToString(offers.PromoExpiryDays) : Convert.ToString(offers.PromoExpiryHours);

                    ddlExpiry.Enabled = true;
                    ddlExpiry.SelectedValue = offers.PromoExpiryDays > 0 ? Days : Hours;
                }
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchOfferPopUp", "LaunchOfferPopUp('Edit Offer');", true);
        }

        /// <summary>
        /// Handles the Click event of the ChkboxChanged control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ChkboxChanged_Click(object sender, EventArgs e)
        {
            if (!chkComp.Checked)
            {
                ddlComp.SelectedValue = "-1";
                ddlComp.Enabled = false;
            }
            else
            {
                ddlComp.Enabled = true;
            }
            if (!chkOffer.Checked)
            {
                wddOffer.ClearSelection();
                wddOffer.Enabled = false;
            }
            else
            {
                wddOffer.Enabled = true;
            }
            if (!chkBucketAward.Checked)
            {
                ddlBucketAwards.SelectedValue = "-1";
                ddlBucketAwards.Enabled = false;
            }
            else
            {
                ddlBucketAwards.Enabled = true;
            }

            if (chkPromoAmount.Checked)
            {
                txtPromoAmount.Enabled = true;
                txtExpiry.Enabled = true;
                ddlExpiry.Enabled = true;
            }
            else
            {
                txtPromoAmount.Enabled = false;
                txtExpiry.Enabled = false;
                ddlExpiry.Enabled = false;
                txtPromoAmount.Text = string.Empty;
                txtExpiry.Text = string.Empty;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSaveOffer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSaveOffer_Click(object sender, EventArgs e)
        {
            ddlComp.BorderColor = System.Drawing.Color.WhiteSmoke;
            wddOffer.BorderColor = System.Drawing.Color.WhiteSmoke;
            ddlBucketAwards.BorderColor = System.Drawing.Color.WhiteSmoke;

            AgreementOffers offers = new AgreementOffers();
            offers.TourID = Convert.ToInt64(lblConfirmationValue.Text);
            bool flagSave = true;
            if (chkComp.Checked)
            {
                if (!ddlComp.SelectedValue.Equals("-1"))
                {
                    offers.OfferTypeComp = true;
                    offers.OfferTypeCompId = Convert.ToInt64(ddlComp.SelectedValue);
                }
                else
                {
                    ddlComp.BorderColor = System.Drawing.Color.Red;
                    flagSave = false;
                }
            }

            if (chkBucketAward.Checked)
            {
                if (!ddlBucketAwards.SelectedValue.Equals("-1"))
                {
                    offers.OfferTypeBucket = true;
                    offers.OfferTypeBucketId = Convert.ToInt64(ddlBucketAwards.SelectedValue);
                }
                else
                {
                    ddlBucketAwards.BorderColor = System.Drawing.Color.Red;
                    flagSave = false;
                }
            }
            if (chkOffer.Checked)
            {
                if (wddOffer.Items.Cast<DropDownItem>().Where(li => li.Selected).Count() > 0)
                {
                    offers.OfferTypeOffer = true;
                    offers.OfferTypeOfferIds = new List<long>();
                    foreach (var item in wddOffer.Items.Cast<DropDownItem>().Where(li => li.Selected))
                    {
                        offers.OfferTypeOfferIds.Add(Convert.ToInt64(item.Value));
                    }
                }
                else
                {
                    wddOffer.BorderColor = System.Drawing.Color.Red;
                    flagSave = false;
                }
            }

            if (chkPromoAmount.Checked)
            {
                if (!string.IsNullOrWhiteSpace(txtPromoAmount.Text) && !string.IsNullOrWhiteSpace(txtExpiry.Text))
                {
                    txtPromoAmount.BorderColor = System.Drawing.Color.White;
                    txtExpiry.BorderColor = System.Drawing.Color.White;
                    offers.OfferTypePromo = true;
                    decimal amount = 0;
                    if (decimal.TryParse(txtPromoAmount.Text, out amount) && amount > 0)
                    {
                        offers.PromoAmount = amount;
                        int expiry = 0;
                        if (int.TryParse(txtExpiry.Text, out expiry) && expiry > 0)
                        {
                            if (ddlExpiry.Text.Equals(Days))
                            {
                                offers.PromoExpiryDays = expiry;
                            }
                            else
                            {
                                offers.PromoExpiryHours = expiry;
                            }

                            flagSave = true;
                        }
                        else
                        {
                            txtExpiry.Text = string.Empty;
                            txtExpiry.BorderColor = System.Drawing.Color.Red;
                            flagSave = false;
                        }
                    }
                    else
                    {
                        txtPromoAmount.Text = string.Empty;
                        txtPromoAmount.BorderColor = System.Drawing.Color.Red;
                        flagSave = false;
                    }

                }
                else
                {
                    txtExpiry.BorderColor = System.Drawing.Color.Red;
                    txtPromoAmount.BorderColor = System.Drawing.Color.Red;
                    flagSave = false;
                }
            }

            if (flagSave)
            {
                AgreementsDAL dal = new AgreementsDAL();
                dal.InsertUpdateAgreementOffers(offers);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CloseEditOfferPopup", "CloseEditOfferPopup();", true);
                InitializePage();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSaveCommission control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSaveCommission_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            lblError.Text = string.Empty;
            bool success = false;
            if (rbCustomerSpend.Checked && !string.IsNullOrWhiteSpace(txtCustomerSpend.Text))
            {
                //Save Customer Spend to DB.
                _scheduleTourDal = new ScheduledTourDAL();
                success = _scheduleTourDal.UpdateTourCommissionStrategy(_tourId, "S", Math.Round(Convert.ToDecimal(txtCustomerSpend.Text), 2), null);
            }
            else if (rbPerBus.Checked && !string.IsNullOrWhiteSpace(txtPerBus.Text))
            {
                //Save Per Bus to DB.
                _scheduleTourDal = new ScheduledTourDAL();
                success = _scheduleTourDal.UpdateTourCommissionStrategy(_tourId, "B", Math.Round(Convert.ToDecimal(txtPerBus.Text), 2), null);
            }
            else if (rbPerCustomer.Checked && !string.IsNullOrWhiteSpace(txtPerCustomer.Text))
            {
                //Save Per Customer to DB.
                _scheduleTourDal = new ScheduledTourDAL();
                success = _scheduleTourDal.UpdateTourCommissionStrategy(_tourId, "C", Math.Round(Convert.ToDecimal(txtPerCustomer.Text), 2), null);
            }
            else if (rbTieredStrategy.Checked && !string.IsNullOrWhiteSpace(ddlTieredStrategy.SelectedValue))
            {
                //Save Tiered Strategy to DB.
                _scheduleTourDal = new ScheduledTourDAL();
                success = _scheduleTourDal.UpdateTourCommissionStrategy(_tourId, "T", 0, Convert.ToInt64(ddlTieredStrategy.SelectedValue));
            }
            else
            {
                lblError.Visible = true;
                lblError.Text = Localize("lblAppAmtErrMsg");
            }
            if (!success)
            {
                lblError.Visible = true;
                lblError.Text = Localize("lblCommErrMsg");
            }
            else
            {
                grdTourDetail.DataSource = new DataTable();
                grdTourDetail.DataBind();
                Tour tourDetail = FetchTourDetailsById(_tourId);
                List<LetterTemplate> letterTemplates = FetchAllLetterTemplates();
                PopulateLetterTemplates(letterTemplates);
                PopulateTourDetails(tourDetail);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideCommisionStartegyPopUp", "HideCommisionStartegyPopUp();", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancelCommission control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelCommission_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divCommisionStartegyPopup');", true);
        }

        /// <summary>
        /// Handles the Click event of the btnExportExcel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            string filename = Localize("ExlFileName");
            Response.ContentType = Localize("ExlContentType");
            Response.AddHeader(Localize("HeaderName"), string.Format(Localize("HeaderValue"), filename));
            Response.Clear();

            MemoryStream result = null;
            try
            {

                DataSet ds = CreateDataTables();
                ExcelHandler exclhndlr = new ExcelHandler();
                result = exclhndlr.ExportToExcel(ds);
                Response.BinaryWrite(result.GetBuffer());
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnExportExcel_Click", "btnExportExcel_Click", ex.Message);
            }
            finally
            {
                if (result != null)
                {
                    result.Dispose();
                }
            }

            Response.End();
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the statusCmbBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void statusCmbBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (statusCmbBox.SelectedValue.Equals("A") && Session["TourStatus"] != null && Session["TourStatus"].ToString() != "A")
            {
                bool statusValueValid = IsStatusCmbBoxValueValid();
                string lblArrivedText = Localize("lblArrivedMessageTxt");
                if (statusValueValid)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchUpdateStatusPopUp", "LaunchUpdateStatusPopUp('Notification');", true);
                    if (!groupPermission.VIEWASSIGNPLAYERPRIVATEOFFER && !groupPermission.VIEWASSIGNPRIVATEAWARD)
                        lblArrivedText = lblArrivedText + string.Format(Localize("PrivateOfferAwardPermissionMsg"), "offers and awards");
                    else if (!groupPermission.VIEWASSIGNPLAYERPRIVATEOFFER)
                        lblArrivedText = lblArrivedText + string.Format(Localize("PrivateOfferAwardPermissionMsg"), "offers");
                    else if (!groupPermission.VIEWASSIGNPRIVATEAWARD)
                        lblArrivedText = lblArrivedText + string.Format(Localize("PrivateOfferAwardPermissionMsg"), "awards");

                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "UpdatelblArrivedMessage", string.Format(@"UpdatelblArrivedMessage('{0}');", lblArrivedText), true);

                }
                else
                {
                    if (Session["TourStatus"] != null)
                        statusCmbBox.SelectedValue = Session["TourStatus"].ToString();
                }

            }

            if (statusCmbBox.SelectedValue.Equals("D") && Session["TourStatus"] != null && Session["TourStatus"].ToString() != "D")
            {
                bool statusValueValid = IsStatusCmbBoxValueValid();
                if (!statusValueValid)
                //      wdwArrivedStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                // else
                {
                    if (Session["TourStatus"] != null)
                        statusCmbBox.SelectedValue = Session["TourStatus"].ToString();
                }

            }
            if ((statusCmbBox.SelectedValue.Equals("A") || statusCmbBox.SelectedValue.Equals("D") || statusCmbBox.SelectedValue.Equals("P")) && Session["TourStatus"] != null && Session["TourStatus"].ToString() == "I")
            {
                bool statusValueValid = IsStatusCmbBoxValueValid();
                if (!statusValueValid)
                //      wdwArrivedStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                // else
                {
                    if (Session["TourStatus"] != null)
                        statusCmbBox.SelectedValue = Session["TourStatus"].ToString();
                }

            }

        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Determines whether [is status CMB box value valid].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is status CMB box value valid]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsStatusCmbBoxValueValid()
        {
            bool isStatusCmbBoxValueValid = true;
            DateTime presentDateTime = DateTime.Now;

            //Its temporary solution for timepicker we need to do through out the project (The hour, using a 12-hour clock from 1 to 12; leading zero for single-digit hour issue)
            DateTime arrivalDateTime = DateTime.Parse(txtStartDate.Text + " " + txtArrivalTime.Text, CultureInfo.InvariantCulture);
            DateTime departDateTime = DateTime.Parse(txtEndDate.Text + " " + txtDepartTime.Text, CultureInfo.InvariantCulture);


            //DateTime arrivalDateTime = DateTime.ParseExact(txtStartDate.Text, Localize("DateFormat"), CultureInfo.InvariantCulture) + DateTime.ParseExact(string.Format(txtArrivalTime.Text, Localize("TimeFormatO")), Localize("TimeFormat"), CultureInfo.InvariantCulture).TimeOfDay;
            //DateTime departDateTime = DateTime.ParseExact(txtEndDate.Text, Localize("DateFormat"), CultureInfo.InvariantCulture) + DateTime.ParseExact(string.Format(txtDepartTime.Text, Localize("TimeFormatO")), Localize("TimeFormat"), CultureInfo.InvariantCulture).TimeOfDay;

            if (((DateTime.Compare(arrivalDateTime, presentDateTime) > 0) && (statusCmbBox.SelectedValue == "A")))
            {
                isStatusCmbBoxValueValid = false;
                ValidationError(false, Localize("TourDetailErrMsg"));
                if (Session["TourStatus"] != null)
                    statusCmbBox.SelectedValue = Session["TourStatus"].ToString();
            }

            if ((DateTime.Compare(departDateTime, presentDateTime) > 0) && (statusCmbBox.SelectedValue == "D"))
            {
                isStatusCmbBoxValueValid = false;
                ValidationError(false, Localize("TourDetailDepAttErrMsg"));
                if (Session["TourStatus"] != null)
                    statusCmbBox.SelectedValue = Session["TourStatus"].ToString();
            }
            if (statusCmbBox.SelectedValue != "I")
            {
                Tour tour = FetchTourDetailsById(_tourId);
                if (tour != null && !tour.TourScheduleStatus)
                {
                    isStatusCmbBoxValueValid = false;
                    ValidationError(false, Localize("TourDetailDepAttErrMsg"));
                    if (Session["TourStatus"] != null)
                        statusCmbBox.SelectedValue = Session["TourStatus"].ToString();
                }
            }
            return isStatusCmbBoxValueValid;
        }

        /// <summary>
        /// Determines whether [is start time empty].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is start time empty]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsStartTimeEmpty()
        {
            bool isStartTimeEmpty = false;

            if (String.IsNullOrWhiteSpace(txtArrivalTime.Text))
            {
                isStartTimeEmpty = true;

            }
            return isStartTimeEmpty;

        }

        /// <summary>
        /// Determines whether [is e nd time empty].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is e nd time empty]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsENdTimeEmpty()
        {
            bool isEndTimeEmpty = false;
            if (String.IsNullOrWhiteSpace(txtDepartTime.Text))
            {
                isEndTimeEmpty = true;

            }
            return isEndTimeEmpty;
        }

        /// <summary>
        /// Determines whether [is start date end date valid].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is start date end date valid]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsStartDateEndDateValid()
        {
            bool isStartDateEndDateValid = true;
            string[] arrivalTime = txtArrivalTime.Text.Split(':');
            if (arrivalTime.Length > 0 && arrivalTime[0].Length == 1)
            {
                txtArrivalTime.Text = "0" + txtArrivalTime.Text;
            }

            string[] departTime = txtDepartTime.Text.Split(':');
            if (departTime[0].Length == 1)
            {
                txtDepartTime.Text = "0" + txtDepartTime.Text;
            }

            DateTime arrivalDateTime = DateTime.ParseExact(txtStartDate.Text, Localize("DateFormat"), CultureInfo.InvariantCulture) + DateTime.ParseExact(txtArrivalTime.Text, Localize("TimeFormat"), CultureInfo.InvariantCulture).TimeOfDay;
            DateTime departDateTime = DateTime.ParseExact(txtEndDate.Text, Localize("DateFormat"), CultureInfo.InvariantCulture) + DateTime.ParseExact(txtDepartTime.Text, Localize("TimeFormat"), CultureInfo.InvariantCulture).TimeOfDay;
            if (arrivalDateTime > departDateTime)
            {
                isStartDateEndDateValid = false;
            }

            return isStartDateEndDateValid;

        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        private void GetUsers()
        {
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lblError.Text = "";
            string AdGroupSites = string.Empty;
            string AdSessionId = string.Empty;
            string LoginName = string.Empty;

            //Getting Session values
            SessionInfo objSessionInfoNew = new SessionInfo();
            try
            {
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];

                UserSessionManager objUserSessionManager = new UserSessionManager();
                UserSessionInfo objUserSessionInfo = new UserSessionInfo();
                objUserSessionInfo.Userid = objSessionInfoNew.LoginName;
                objUserSessionInfo.UpdatedDate = DateTime.Now;
                objUserSessionInfo.UpdatedBy = objSessionInfoNew.LoginName;
                objUserSessionInfo.LoginDateTime = DateTime.Now;
                objUserSessionInfo.LastActivitydatetime = DateTime.Now;
                objUserSessionInfo.IPAddress = lstrDeviceIP;
                objUserSessionInfo.UserGroups = objSessionInfoNew.ADGroups;
                objUserSessionInfo.ADGroupName = objSessionInfoNew.ADGroupName;

                if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "1")
                {
                    SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                    Response.Redirect("Home.aspx");
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "2")
                {
                    ViewState["PasswordValidity1"] = "0";
                    HideProgressBar();
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "3")
                {
                    ViewState["PasswordValidity1"] = "0";
                    HideProgressBar();
                }
                else
                {
                    GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUsers", "PlayerDashBoard.aspx.cs", ex.Message);
                HideProgressBar();
            }
        }

        /// <summary>
        /// Gets the active directory users.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        private void GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {
            string adsgroup = null;
            string AdGroupSites = string.Empty;
            string LoginName = string.Empty;
            bool _loginSuccess = false;
            string AdSessionId = string.Empty;
            string domainName = string.Empty;
            PlayerManager objPlayerManager = new PlayerManager();

            UserSessionManager objUserSessionManager = new UserSessionManager();
            try
            {
                LoginManager objLoginManager = new LoginManager();

                #region GET ActiveDirectoryGroups
                domainName = objUserSessionInfo.ADGroupName;
                ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(domainName);
                List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, TxtAuthorisationPwd.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO
                #endregion

                if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        ;
                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }

                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    Session["ADGroupList"] = adsgroup;

                    ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                    LoginName = objUserSessionInfo.Userid;

                    ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;

                    #region Check Password Expiration
                    try
                    {
                        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                        {
                            ViewState["PasswordValidity1"] = "3";
                            Session["PasswordChgMsg"] = Localize("PasswordChgMsg");
                            string Message = Localize("ScriptMgrPwdChgErrMsg"); ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("alertTxt"), string.Format(Localize("FirstLoginErrMsg"), Message), true);
                            HideProgressBar();
                        }
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            _loginSuccess = true;
                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {
                            ViewState["PasswordValidity1"] = "1";
                            objUserSessionInfo.UserGroups = adsgroup;
                            SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            AdSessionId = Convert.ToString(SessionId);
                            HideProgressBar();
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = "2";
                            string Message = Localize("PasswordExpErrMsg"); ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("alertTxt"), string.Format(Localize("DivPopTxt"), Message), true);
                            HideProgressBar();
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.Message);
                    }
                    #endregion
                }
                else
                {
                    lblAuthError.Text = Localize("LblInvalidPwdErrMsg");
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnPopupOK_Click", "ViewTourDetails", Localize("LblInvalidPwdErrMsg"));
                    HideProgressBar();
                }
            }
            catch (Exception ex)
            {
                lblAuthError.Text = Localize("LblInvalidPwdErrMsg");
                ErrorLoggerDAL.ErrorLog("btnPopupOK_Click", "ViewTourDetails", ex.Message);
                HideProgressBar();
            }
            if (_loginSuccess)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp();", true);
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (ViewState["RemoveClick"] != null && ViewState["RemoveClick"].ToString().Equals("true", StringComparison.InvariantCultureIgnoreCase))
                {
                    ViewState["RemoveClick"] = null;
                    var playerDetail = new ScheduledTourDAL().GetPlayerDetailsByTourID(Convert.ToInt64(lblConfirmationValue.Text), ViewState["RemovePlayerId"].ToString()).FirstOrDefault();
                    RemovePlayerFromManifest(ViewState["RemovePlayerId"].ToString());
                    if (playerDetail != null)
                    {
                        FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text, null, objSessionInfo.LoginName, null, null, playerDetail.PlayerID, Convert.ToInt64(HttpContext.Current.Session["DefaultProp"]), OverRideType.RemoveManifest, objSessionInfo.LoginName, playerDetail.PlayerID, Convert.ToInt64(ddlReason.SelectedValue), null);
                    }
                    //Hide Progress Bar
                    HideProgressBar();
                }
                else
                {
                    HideProgressBar();
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchRemovePlayerPopUp", "LaunchRemovePlayerPopUp('Notification');", true);
                }
            }
            else
            {
                lblError.Text = Localize("LblInvalidPwdErrMsg");
                ViewState["password1"] = string.Empty;
                HideProgressBar();
            }
        }
        /// <summary>
        /// Sets the dates minimum maximum value.
        /// </summary>
        private void SetDatesMinMaxValue()
        {
            //Setting the Start and End Date
            //CalendarViewmaster.MinDate = DateTime.Now;
            //WebMonthCalendarEndDate.MinDate = DateTime.Now;
            //if (!string.IsNullOrEmpty(txtEndDate.Text))
            //{
            //    CalendarViewmaster.MinDate = DateTime.Now;
            //    CalendarViewmaster.MaxDate = DateTime.ParseExact(txtEndDate.Text, Localize("DateFormat"), CultureInfo.InvariantCulture);// Convert.ToDateTime(String.Format("{0:yyyy/MM/dd}", txtEndDate.Text));
            //    WebMonthCalendarEndDate.MinDate = DateTime.ParseExact(txtStartDate.Text, Localize("DateFormat"), CultureInfo.InvariantCulture);// Convert.ToDateTime(String.Format("{0:yyyy/MM/dd}", txtStartDate.Text));
            //}
        }

        /// <summary>
        /// Safes the js.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        private bool SafeJS(string one)
        {
            if (one.Contains("\r")) return false;
            if (one.Contains("\n")) return false;
            if (one.Contains("'")) return false;
            return true;
        }

        /// <summary>
        /// HTML2s the database.
        /// </summary>
        /// <param name="input">The input.</param>
        /// <param name="useToken">if set to <c>true</c> [use token].</param>
        /// <param name="useSample">if set to <c>true</c> [use sample].</param>
        /// <param name="userLogo">if set to <c>true</c> [user logo].</param>
        /// <returns></returns>
        private string Html2DB(string input, bool useToken = true, bool useSample = false, bool userLogo = false)
        {
            string output = input;
            foreach (LetterTemplateToken token in _objTokens)
            {
                if (token.Token.Contains("\""))
                {
                    foreach (Logo logo in _objLogos)
                    {
                        string findstring = HTMLToken(token.Token.Replace(Localize("NameTxt"), logo.Name));
                        if (userLogo && output.Contains(findstring))
                        {
                            string base64String = string.Format(Localize("DataImg"), Convert.ToBase64String(logo.LogoImg));
                            string imgHtml = string.Format(Localize("SrcTxt"), base64String);
                            output = output.Replace(findstring, imgHtml);
                        }
                        else if (useToken)
                        {
                            output = output.Replace(findstring, token.Token.Replace(Localize("NameTxt"), logo.Name));
                        }
                    }
                }
            }
            return output;
        }

        /// <summary>
        /// ds the b2 HTML.
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns></returns>
        private string DB2Html(string input)
        {
            string output = input;
            foreach (LetterTemplateToken token in _objTokens)
            {
                if (token.Token.Contains("\""))
                {
                    foreach (Logo logo in _objLogos)
                    {
                        output = output.Replace(token.Token.Replace(Localize("NameTxt"), logo.Name), HTMLToken(token.Token.Replace(Localize("NameTxt"), logo.Name)));
                    }
                }
                else
                {
                    output = output.Replace(token.Token, HTMLToken(token.Token));
                }
            }
            return output;
        }

        /// <summary>
        /// Gets the updated tour details.
        /// </summary>
        /// <returns></returns>
        private Tour GetUpdatedTourDetails()
        {
            Tour _tourUpdate = new Tour();
            _tourUpdate.TourID = _tourId;
            _tourUpdate.StartDate = DateTime.ParseExact(txtStartDate.Text, Localize("DateFormat"), CultureInfo.InvariantCulture) + DateTime.ParseExact(txtArrivalTime.Text, Localize("TimeFormat"), CultureInfo.InvariantCulture).TimeOfDay;
            _tourUpdate.EndDate = DateTime.ParseExact(txtEndDate.Text, Localize("DateFormat"), CultureInfo.InvariantCulture) + DateTime.ParseExact(txtDepartTime.Text, Localize("TimeFormat"), CultureInfo.InvariantCulture).TimeOfDay;
            _tourUpdate.LetterName = letterTmpltCmbBox.SelectedItem.Text;
            _tourUpdate.LetterTemplateID = Convert.ToInt64(letterTmpltCmbBox.SelectedValue);
            _tourUpdate.Status = statusCmbBox.SelectedValue;
            _tourUpdate.Notes = txtComments.Value;
            _tourUpdate.NumberOfNights = string.IsNullOrEmpty(lblNoOfNightValue.Text) ? 0 : Convert.ToInt16(lblNoOfNightValue.Text);
            _tourUpdate.Meals = string.IsNullOrEmpty(lblMealsValue.Text) ? 0 : Convert.ToDecimal(lblMealsValue.Text);
            _tourUpdate.AdCoOp = string.IsNullOrEmpty(txtAdcoopValue.Text) ? 0 : Convert.ToDecimal(txtAdcoopValue.Text);
            _tourUpdate.OtherDebt = string.IsNullOrEmpty(txtOtherDebtsValue.Text) ? 0 : Convert.ToDecimal(txtOtherDebtsValue.Text);
            int.TryParse(DdlBucket.SelectedValue, out int bucketViewId);
            _tourUpdate.Benefits = new List<Benefit>
            {
                new Benefit
                {
                    BucketViewID = bucketViewId
                }
            };

            return _tourUpdate;

        }

        /// <summary>
        /// Initializes the page.
        /// </summary>
        private void InitializePage()
        {
            try
            {
                LoadStatuses();
                grdTourDetail.DataSource = new DataTable();
                grdTourDetail.DataSource = new DataTable();
                grdTourDetail.DataBind();
                Tour tourDetail = FetchTourDetailsById(_tourId);
                List<LetterTemplate> letterTemplates = FetchAllLetterTemplates();
                PopulateLetterTemplates(letterTemplates);
                PopulateTourDetails(tourDetail);
                BindBucketViews(tourDetail);
                uc_GroupSearchView.StartDate = _tourStartdate = tourDetail.StartDate.ToString(DateTimeFormats.MM_dd_yyyy);
                uc_GroupSearchView.EndDate = _tourEndDate = tourDetail.EndDate.ToString(DateTimeFormats.MM_dd_yyyy);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Gets the number of nights.
        /// </summary>
        /// <returns></returns>
        private int GetNumberOfNights()
        {
            int nights = 0;

            try
            {
                DateTime startDate = DateTime.ParseExact(txtStartDate.Text, Localize("DateFormat"), CultureInfo.InvariantCulture);
                DateTime endDate = DateTime.ParseExact(txtEndDate.Text, Localize("DateFormat"), CultureInfo.InvariantCulture);

                //DateTime startDate = Convert.ToDateTime(txtStartDate.Text);
                //DateTime endDate = Convert.ToDateTime(txtEndDate.Text);

                if (!String.IsNullOrWhiteSpace(txtArrivalTime.Text) && !String.IsNullOrWhiteSpace(txtDepartTime.Text))
                {
                    TimeSpan arrivalTime = DateTime.ParseExact(txtArrivalTime.Text, Localize("TimeFormat"), CultureInfo.InvariantCulture).TimeOfDay;
                    TimeSpan departTime = DateTime.ParseExact(txtDepartTime.Text, Localize("TimeFormat"), CultureInfo.InvariantCulture).TimeOfDay;
                    DateTime dt1 = startDate + arrivalTime;
                    DateTime dt2 = endDate + departTime;
                    nights = (dt2.Date - dt1.Date).Days;
                }
            }
            catch (Exception)
            {
            }
            return nights;
        }


        /// <summary>
        /// Populates the letter templates.
        /// </summary>
        /// <param name="letterTemplates">The letter templates.</param>
        private void PopulateLetterTemplates(List<LetterTemplate> letterTemplates)
        {
            List<LetterTemplate> letterTemplateList = new List<LetterTemplate>();
            foreach (var template in letterTemplates)
            {
                letterTemplateList.Add(new LetterTemplate { ID = template.ID, Name = template.Name });
            }

            letterTmpltCmbBox.DataSource = letterTemplateList;
            letterTmpltCmbBox.DataTextField = "Name";
            letterTmpltCmbBox.DataValueField = "ID";
            letterTmpltCmbBox.DataBind();
        }

        /// <summary>
        /// Populates the comp items.
        /// </summary>
        private void PopulateCompItems()
        {
            List<TransportationOffer> bucketAwardList = new TransportationOffersDAL().GetActiveCompItems();
            bucketAwardList.Insert(0, new TransportationOffer { OfferType = "C", OfferName = Localize("SelectTxt"), OfferID = -1 });
            if (bucketAwardList != null && bucketAwardList.Count > 0)
            {
                ddlComp.DataSource = bucketAwardList;
                ddlComp.DataTextField = "OfferName";
                ddlComp.DataValueField = "OfferID";
                ddlComp.DataBind();
            }
        }

        /// <summary>
        /// Populates the bucket award.
        /// </summary>
        private void PopulateBucketAward()
        {
            List<TransportationOffer> bucketAwardList = new TransportationOffersDAL().GetActiveBucketAwardOffer().Where(x => !x.IsKiosk).ToList();
            bucketAwardList.Insert(0, new TransportationOffer { OfferType = "O", Name = Localize("SelectTxt"), ID = -1 });
            if (bucketAwardList != null && bucketAwardList.Count > 0)
            {
                ddlBucketAwards.DataSource = groupPermission.VIEWASSIGNPRIVATEAWARD ? bucketAwardList : bucketAwardList.Where(o => !o.IsPrivate);
                ddlBucketAwards.DataTextField = "Name";
                ddlBucketAwards.DataValueField = "ID";
                ddlBucketAwards.DataBind();
            }
        }

        /// <summary>
        /// Populates the offer.
        /// </summary>
        private void PopulateOffer()
        {
            _tourManager = new TourManager();
            List<MasterOffer> offers = _tourManager.GetActiveOfferMaster();
            if (offers != null && offers.Count > 0)
            {
                offers.Insert(0, new MasterOffer { OfferName = Localize("SelectTxt"), OfferMasterId = 0 });
                wddOffer.DataSource = groupPermission.MANAGEPRIVATEOFFER ? offers : offers.Where(o => !o.IsPrivate);
                wddOffer.TextField = "OfferName";
                wddOffer.ValueField = "OfferMasterId";
                wddOffer.DataBind();
                wddOffer.Items[0].Enabled = false;
            }
        }

        /// <summary>
        /// Fetches the tour details by identifier.
        /// </summary>
        /// <param name="tourId">The tour identifier.</param>
        /// <returns></returns>
        private Tour FetchTourDetailsById(long tourId)
        {
            _scheduleTourDal = new ScheduledTourDAL();
            _tour = _scheduleTourDal.GetTourDetailsByTourID(tourId);
            return _tour;
        }


        /// <summary>
        /// Fetches all letter templates.
        /// </summary>
        /// <returns></returns>
        private List<LetterTemplate> FetchAllLetterTemplates()
        {
            _letterTemplateDAL = new LetterTemplateDAL();
            List<LetterTemplate> letterTemplates = _letterTemplateDAL.GetLetterTemplate(new LetterTemplate() { Active = true });
            return letterTemplates;
        }

        /// <summary>
        /// Gets the commission strategy from code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="amount">The amount.</param>
        /// <returns></returns>
        private string GetCommissionStrategyFromCode(string code, decimal amount)
        {
            txtPerCustomer.Text = string.Empty;
            txtPerBus.Text = string.Empty;
            txtCustomerSpend.Text = string.Empty;
            if (!string.IsNullOrWhiteSpace(code))
            {
                if (code == ((char)CommissionStrategy.PerCustomer).ToString())
                {
                    rbPerCustomer.Checked = true;
                    txtPerCustomer.Text = Math.Round(amount, 2).ToString();
                    return Per_Customer;
                }
                else if (code == ((char)CommissionStrategy.CustomerSpend).ToString())
                {
                    rbCustomerSpend.Checked = true;
                    txtCustomerSpend.Text = Math.Round(amount, 2).ToString();
                    return Customer_Spend;
                }
                else if (code == ((char)CommissionStrategy.PerBus).ToString())
                {
                    rbPerBus.Checked = true;
                    txtPerBus.Text = Math.Round(amount, 2).ToString();
                    return Per_Bus;
                }
                else if (code == ((char)CommissionStrategy.TieredStrategy).ToString())
                {
                    rbTieredStrategy.Checked = true;
                    return Tiered_Strategy;
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// Populates the tour details.
        /// </summary>
        /// <param name="tour">The tour.</param>
        private void PopulateTourDetails(Tour tour)
        {
            if (tour != null)
            {
                lblAgreementValue.Text = tour.AgreementName;
                lblDestinationValue.Text = tour.PropertyName;
                lblScheduleNameValue.Text = tour.ScheduleName;

                txtStartDate.Text = String.Format(Localize("DateFormatO"), tour.StartDate).Replace('-', '/');
                txtEndDate.Text = String.Format(Localize("DateFormatO"), tour.EndDate).Replace('-', '/');
                lblArrivalTimeValue.Text = String.Format(Localize("TimeFormatBracesO"), new DateTime(tour.TourArrival.Ticks));
                txtArrivalTime.Text = String.Format(Localize("TimeFormatBracesO"), new DateTime(tour.TourArrival.Ticks));
                lblDepartTimeValue.Text = String.Format(Localize("TimeFormatBracesO"), new DateTime(tour.TourDepart.Ticks));
                txtDepartTime.Text = String.Format(Localize("TimeFormatBracesO"), new DateTime(tour.TourDepart.Ticks));
                lblOperatorValue.Text = tour.OperatorName;
                lblCarrierValue.Text = tour.CarrierName;
                lblCOO.Text = tour.CityOfOrigin;
                lblTypeValue.Text = tour.OperatorType;
                lblScheduleTypeValue.Text = tour.ScheduleType;
                if (tour.NumberOfNights > 0)
                    lblNoOfNightValue.Text = tour.NumberOfNights.ToString();
                else
                {
                    int NumberOfNights = 0;
                    lblNoOfNightValue.Text = NumberOfNights.ToString();
                }
                DdlBucket.Visible = false;
                string offerName = string.Empty;
                if (tour.Benefits != null)
                {
                    tour.Benefits.ForEach(o =>
                    {
                        if (string.IsNullOrEmpty(offerName))
                        {
                            offerName = o.BenefitName;
                        }
                        else
                        {
                            offerName += $", {o.BenefitName}";
                        }
                    });

                    lblOfferValue.Text = offerName;
                    if (tour.Benefits.Any(o => o.BenefitType.Equals('C')))
                    {
                        DdlBucket.Visible = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(tour.LetterName))
                {
                    var listItem = letterTmpltCmbBox.Items.Cast<System.Web.UI.WebControls.ListItem>().FirstOrDefault(li => li.Text.Equals(tour.LetterName));

                    if (listItem != null)
                    { listItem.Selected = true; }
                }

                statusCmbBox.SelectedValue = tour.Status;
                Session["TourStatus"] = tour.Status;
                if (tour.Status.Equals("A"))
                {
                    btnEdit.Enabled = groupPermission.TM_OVERRIDEEDITTOUR;
                    btnAdd.Enabled = groupPermission.TM_OVERRIDEEDITTOUR;
                    btnImport.Enabled = groupPermission.TM_OVERRIDEEDITTOUR;
                    btnChange.Enabled = false;
                }
                lblConfirmationValue.Text = tour.ConfirmationNumber.ToString();
                lblCommisionStrategyValue.Text = GetCommissionStrategyFromCode(tour.CommissionStrategy, tour.Amount);
                lblTieredID.Text = tour.TieredStrategyID.ToString();
                lblPassengersValue.Text = string.Format("{0}/{1}", tour.PassengersEnrolled, tour.MaxPassengers);
                lblhiddenMaxValue.Text = tour.MaxPassengers.ToString();
                lblAmountValue.Text = tour.Amount.ToString();
                lblAgreementId.Text = tour.AgreementID.ToString();
                lblAgreementScheduleID.Text = tour.AgreementScheduleID.ToString();
                txtComments.InnerText = tour.Notes;
                lblPropertyID.Text = tour.PropertyID.ToString();
                tour.Meals = Math.Round(tour.Meals, 2);
                lblMealsValue.Text = tour.Meals.ToString();
                tour.AdCoOp = Math.Round(tour.AdCoOp, 2);
                txtAdcoopValue.Text = tour.AdCoOp.ToString();
                tour.OtherDebt = Math.Round(tour.OtherDebt, 2);
                txtOtherDebtsValue.Text = tour.OtherDebt.ToString();

                //Binding Players Associated with the 
                if (tour.TourPlayerDetailsList != null && tour.TourPlayerDetailsList.Count > 0)
                {
                    grdTourDetail.ClearDataSource();
                    grdTourDetail.DataSource = tour.TourPlayerDetailsList;
                    grdTourDetail.DataBind();
                }
                else
                {
                    grdTourDetail.ClearDataSource();
                    grdTourDetail.DataSource = new List<TourPlayerDetails>();
                    grdTourDetail.DataBind();
                }
            }
        }

        /// <summary>
        /// Loads the statuses.
        /// </summary>
        private void LoadStatuses()
        {

            List<Status> StatusList = new List<Status>();
            if (!string.IsNullOrWhiteSpace(statusCmbBox.SelectedValue) && statusCmbBox.SelectedValue == "A")
            {
                StatusList.Add(new Status { StatusValue = "A", StatusDescription = Localize("StatusArrived") });
                StatusList.Add(new Status { StatusValue = "D", StatusDescription = Localize("StatusDeparted") });
                StatusList.Add(new Status { StatusValue = "I", StatusDescription = Localize("StatusInactive") });
            }
            else
            {
                StatusList.Add(new Status { StatusValue = "A", StatusDescription = Localize("StatusArrived") });
                StatusList.Add(new Status { StatusValue = "P", StatusDescription = Localize("StatusPending") });
                StatusList.Add(new Status { StatusValue = "D", StatusDescription = Localize("StatusDeparted") });
                StatusList.Add(new Status { StatusValue = "I", StatusDescription = Localize("StatusInactive") });
            }


            statusCmbBox.DataSource = StatusList;
            statusCmbBox.DataTextField = "StatusDescription";
            statusCmbBox.DataValueField = "StatusValue";
            statusCmbBox.DataBind();

        }

        /// <summary>
        /// Creates the data tables.
        /// </summary>
        /// <returns></returns>
        private DataSet CreateDataTables()
        {
            DataTable tableCommon = new DataTable();
            tableCommon.Columns.Add(Localize("TableCommonHeader"), typeof(string));
            tableCommon.Columns.Add(Localize("TableCommonBlank"), typeof(string));
            tableCommon.Columns.Add(Localize("TableCommonValue"), typeof(string));

            DataRow drCommon = tableCommon.NewRow();
            drCommon["Header"] = Localize("DrCommonHeader");
            drCommon["Blank"] = "";
            drCommon["Value"] = lblConfirmationValue.Text;

            DataRow drCommon1 = tableCommon.NewRow();
            drCommon1["Header"] = Localize("DrCommon1Header");
            drCommon1["Blank"] = "";
            drCommon1["Value"] = lblCarrierValue.Text;

            DataRow drCommon2 = tableCommon.NewRow();
            drCommon2["Header"] = Localize("DrCommon2Header");
            drCommon2["Blank"] = "";
            drCommon2["Value"] = lblOperatorValue.Text;

            DataRow drCommon3 = tableCommon.NewRow();
            drCommon3["Header"] = Localize("DrCommon3Header");
            drCommon3["Blank"] = "";
            drCommon3["Value"] = lblScheduleTypeValue.Text;

            DataRow drCommon4 = tableCommon.NewRow();
            drCommon4["Header"] = Localize("DrCommon4Header");
            drCommon4["Blank"] = "";
            drCommon4["Value"] = lblPassengersValue.Text;
            tableCommon.Rows.Add(drCommon);
            tableCommon.Rows.Add(drCommon1);
            tableCommon.Rows.Add(drCommon2);
            tableCommon.Rows.Add(drCommon3);
            tableCommon.Rows.Add(drCommon4);


            DataTable table = new DataTable();
            table.Columns.Add(Localize("TableColumnProperty"), typeof(string));

            table.Columns.Add(Localize("TableColumnCardNumber"), typeof(string));
            table.Columns.Add(Localize("TableColumnFullName"), typeof(string));

            table.Columns.Add(Localize("TableColumnDOB"), typeof(string));
            table.Columns.Add(Localize("TableColumnTier"), typeof(string));
            table.Columns.Add(Localize("TableColumnGroupName"), typeof(string));

            table.Columns.Add(Localize("TableColumnAddress"), typeof(string));
            table.Columns.Add(Localize("TableColumnCity"), typeof(string));
            table.Columns.Add(Localize("TableColumnState"), typeof(string));

            table.Columns.Add(Localize("TableColumnZip"), typeof(string));
            table.Columns.Add(Localize("TableColumnCountry"), typeof(string));
            table.Columns.Add(Localize("TableColumnUserID"), typeof(string));
            table.Columns.Add(Localize("TableColumnDateAdded"), typeof(string));

            Tour tour = FetchTourDetailsById(_tourId);

            if (tour.TourPlayerDetailsList != null)
            {
                foreach (TourPlayerDetails row in tour.TourPlayerDetailsList)
                {
                    table.Rows.Add(lblDestinationValue.Text, row.UniversalPlayerID, (row.FirstName + row.LastName), row.DOB.ToString("dd/MM/yyyy"), row.Tier, row.GroupName, row.Address, row.City, row.State, row.ZipCode, row.Country, row.CreatedBy, row.CreatedDate);
                }
            }
            //Notes table
            DataTable tableNotes = new DataTable();
            tableNotes.Columns.Add(Localize("TableNotesHeader"), typeof(string));
            tableNotes.Columns.Add(Localize("TableNotesValue"), typeof(string));

            DataRow drNotes = tableNotes.NewRow();
            drNotes["Header"] = Localize("DrNotes");
            drNotes["Value"] = string.Empty;

            DataRow drFilters = tableNotes.NewRow();
            drFilters["Header"] = Localize("DrFiltersHeader");
            drFilters["Value"] = Localize("DrFiltersValue");

            DataRow drRunBy = tableNotes.NewRow();
            drRunBy["Header"] = Localize("DrRunByHeader");
            drRunBy["Value"] = Localize("DrRunByValue");

            DataRow drSortBy = tableNotes.NewRow();
            drSortBy["Header"] = Localize("DrSortByHeader");
            drSortBy["Value"] = Localize("DrSortByValue");

            DataRow drTotals = tableNotes.NewRow();
            drTotals["Header"] = Localize("drTotalsHeader");
            drTotals["Value"] = Localize("drTotalsValue");

            DataRow drPermission = tableNotes.NewRow();
            drPermission["Header"] = Localize("DrPermissionHeader");
            drPermission["Value"] = Localize("DrPermissionValue");

            tableNotes.Rows.Add(drNotes);
            tableNotes.Rows.Add(drFilters);
            tableNotes.Rows.Add(drRunBy);
            tableNotes.Rows.Add(drSortBy);
            tableNotes.Rows.Add(drTotals);
            tableNotes.Rows.Add(drPermission);

            //table for definitions

            DataTable tableDefinitions = new DataTable();
            tableDefinitions.Columns.Add("Header", typeof(string));
            tableDefinitions.Columns.Add("Value", typeof(string));

            DataRow drDefinitions = tableDefinitions.NewRow();
            drDefinitions["Header"] = "Definitions:";
            drDefinitions["Value"] = string.Empty;

            DataRow drProperty = tableDefinitions.NewRow();
            drProperty["Header"] = Localize("DrPropertyHeader");
            drProperty["Value"] = Localize("DrPropertyValue");

            DataRow drConfirmationNumber = tableDefinitions.NewRow();
            drConfirmationNumber["Header"] = Localize("DrConfirmationNumberHeader");
            drConfirmationNumber["Value"] = Localize("DrConfirmationNumberValue");

            DataRow drCarrier = tableDefinitions.NewRow();
            drCarrier["Header"] = Localize("DrCarrierHeader");
            drCarrier["Value"] = Localize("DrCarrierValue");

            DataRow drOperator = tableDefinitions.NewRow();
            drOperator["Header"] = Localize("DrOperatorHeader");
            drOperator["Value"] = Localize("DrOperatorValue");

            DataRow drType = tableDefinitions.NewRow();
            drType["Header"] = Localize("DrTypeHeader");
            drType["Value"] = Localize("DrTypeValue");

            DataRow drTotalPassengers = tableDefinitions.NewRow();
            drTotalPassengers["Header"] = Localize("DrTotalPassengersHeader");
            drTotalPassengers["Value"] = Localize("DrTotalPassengersValue");

            DataRow drPropertyDefinition = tableDefinitions.NewRow();
            drPropertyDefinition["Header"] = Localize("DrPropertyDefinitionHeader");
            drPropertyDefinition["Value"] = Localize("DrPropertyDefinitionValue");

            DataRow drCardNumber = tableDefinitions.NewRow();
            drCardNumber["Header"] = Localize("DrCardNumberHeader");
            drCardNumber["Value"] = Localize("DrCardNumberValue");

            DataRow drFullName = tableDefinitions.NewRow();
            drFullName["Header"] = Localize("DrFullNameHeader");
            drFullName["Value"] = Localize("DrFullNameValue");

            DataRow drDOB = tableDefinitions.NewRow();
            drDOB["Header"] = Localize("DrDOBHeader");
            drDOB["Value"] = Localize("DrDOBValue");

            DataRow drAddress1 = tableDefinitions.NewRow();
            drAddress1["Header"] = Localize("DrAddress1Header");
            drAddress1["Value"] = Localize("DrAddress1Value");

            DataRow drAddress2 = tableDefinitions.NewRow();
            drAddress2["Header"] = Localize("DrAddress2Header");
            drAddress2["Value"] = Localize("DrAddress2Value");

            DataRow drCity = tableDefinitions.NewRow();
            drCity["Header"] = Localize("DrCityHeader");
            drCity["Value"] = Localize("DrCityValue");

            DataRow drState = tableDefinitions.NewRow();
            drState["Header"] = Localize("DrStateHeader");
            drState["Value"] = Localize("DrStateValue");

            DataRow drZipCode = tableDefinitions.NewRow();
            drZipCode["Header"] = Localize("DrZipCodeHeader");
            drZipCode["Value"] = Localize("DrZipCodeValue");

            DataRow drUserID = tableDefinitions.NewRow();
            drUserID["Header"] = Localize("DrUserIDHeader");
            drUserID["Value"] = Localize("DrUserIDValue");

            DataRow drDateAdded = tableDefinitions.NewRow();
            drDateAdded["Header"] = Localize("DrDateAddedHeader");
            drDateAdded["Value"] = Localize("DrDateAddedValue");

            tableDefinitions.Rows.Add(drDefinitions);
            tableDefinitions.Rows.Add(drProperty);
            tableDefinitions.Rows.Add(drConfirmationNumber);
            tableDefinitions.Rows.Add(drCarrier);
            tableDefinitions.Rows.Add(drOperator);
            tableDefinitions.Rows.Add(drType);
            tableDefinitions.Rows.Add(drTotalPassengers);
            tableDefinitions.Rows.Add(drPropertyDefinition);
            tableDefinitions.Rows.Add(drCardNumber);
            tableDefinitions.Rows.Add(drFullName);
            tableDefinitions.Rows.Add(drDOB);
            tableDefinitions.Rows.Add(drAddress1);
            tableDefinitions.Rows.Add(drAddress2);
            tableDefinitions.Rows.Add(drCity);
            tableDefinitions.Rows.Add(drState);
            tableDefinitions.Rows.Add(drZipCode);
            tableDefinitions.Rows.Add(drUserID);
            tableDefinitions.Rows.Add(drDateAdded);

            DataSet ds = new DataSet();
            ds.Tables.AddRange(new DataTable[] { tableCommon, table, tableNotes, tableDefinitions });
            return ds;

        }

        /// <summary>
        /// Populates the imported data.
        /// </summary>
        private void PopulateImportedData()
        {
            try
            {
                List<string> existingUniversalIds = new List<string>();
                List<string> universalIDList = (List<string>)Session["Selected_Tour_Player"];
                List<string> duplicatedUniversalIds = new List<string>();
                string header = string.Empty;
                string playerIds = string.Empty;
                string message = string.Empty;

                for (int rowCount = 0; rowCount < grdTourDetail.Rows.Count; rowCount++)
                {
                    GridRecord one = grdTourDetail.Rows[rowCount];
                    TourPlayerDetails onekey = one.DataItem as TourPlayerDetails;
                    existingUniversalIds.Add(onekey.UniversalPlayerID.Trim());
                }


                foreach (string universalid in universalIDList)
                {
                    if (existingUniversalIds.Contains(universalid.Trim()))
                    {
                        duplicatedUniversalIds.Add(universalid);
                    }
                }

                foreach (string id in duplicatedUniversalIds)
                {
                    universalIDList.Remove(id);
                }

                if ((universalIDList.Count + existingUniversalIds.Count) > Convert.ToInt32(lblhiddenMaxValue.Text))
                {
                    header = Localize("WdwMaxPassengerLimitCaption");
                    message = Localize("Panel8ErrMsg");
                    ShowErrorPopup(header, playerIds, message);
                    return;
                }
                List<TourPlayerDetails> playerDetailsList = new List<TourPlayerDetails>();
                Dictionary<string, List<string>> failedPlayers = new Dictionary<string, List<string>>()
                {
                    { GlobalConstants.EXCLUDED_PLAYER , new List<string>()},
                    { GlobalConstants.VICTIM_PLAYER , new List<string>()},
                    { GlobalConstants.OVERLAPPED_PLAYER, new List<string>()},
                    { GlobalConstants.DECEASED_PLAYER, new List<string>()},
                    { GlobalConstants.ARCHIVED_PLAYER, new List<string>()}
                };

                long tourID;
                SessionInfo _objSessionInfo = null;
                if (Session["UserSessionData"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }

                if (long.TryParse(lblConfirmationValue.Text, out tourID))
                {
                    long issuancePropertyId = Convert.ToInt64(Session["DefaultProp"]);
                    _tourManager.ValidateAndAssociatePlayersToTour(universalIDList, playerDetailsList, failedPlayers, GlobalConstants.PLAYER_ADDED, groupPermission.DAPOVERRIDE, _objSessionInfo?.LoginName, tourID, issuancePropertyId);
                    ViewState["FailedPlayer"] = failedPlayers;
                    if (playerDetailsList != null && playerDetailsList.Count > 0)
                    {
                        SessionInfo sessionInfo = null;
                        if (Session["UserSessionData"] != null)
                        {
                            sessionInfo = (SessionInfo)Session["UserSessionData"];

                            if (!string.IsNullOrWhiteSpace(statusCmbBox.SelectedValue) && statusCmbBox.SelectedValue == "A")
                            {
                                bool isAnyException = false;
                                foreach (TourPlayerDetails player in playerDetailsList)
                                {

                                    long restrictedPropertyId = Convert.ToInt64(lblPropertyID.Text);
                                    long tourId = Convert.ToInt64(lblConfirmationValue.Text);
                                    int.TryParse(DdlBucket.SelectedValue, out int bucketViewId);
                                    long.TryParse(hdnCompItemId.Value, out long compItemId);
                                    string userIpAddress = Request.UserHostAddress;
                                    _tourManager.MarkTourAsArrived(tourId, sessionInfo.LoginName, restrictedPropertyId, issuancePropertyId, issuancePropertyId, bucketViewId, BucketInfoCollection, compItemId, ADUserGroupId, userIpAddress, player.PlayerID, SessionUserId, ref isAnyException, groupPermission.DAPOVERRIDE, adUserGroupIds: GetADGroupsIds(), hasDapOverridePermission: groupPermission.DAPOVERRIDE, hasPrivateOfferPermission: groupPermission.VIEWASSIGNPLAYERPRIVATEOFFER, hasPrivateAwardPermission: groupPermission.VIEWASSIGNPRIVATEAWARD);
                                }
                                if (isAnyException)
                                {
                                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), Globalize(GlobalResourceKeys.GENERIC_ERROR));
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), Globalize(GlobalResourceKeys.ALERT_KEY), method, true);
                                }
                            }
                        }
                        InitializePage();
                    }
                }

                if (failedPlayers.Count > 0)
                {
                    ShowErrorPopup();
                }
            }
            finally
            {
                Session["Selected_Tour_Player"] = null;
            }
        }

        private void ShowErrorPopup(string header, string playerids, string message)
        {
            ucMessage.ShowCloseIcon = false;
            ucMessage.ShowProceedButton = true;
            ucMessage.ProceedButtonText = Globalize("Ok");
            ucMessage.ShowCloseButton = false;
            message = playerids + "<br/>" + message;
            ucMessage.HeaderText = header;
            ucMessage.BodyText = message;
            ucMessage.ModalType = Enums.ModalType.Error;
            ucMessage.ShowMessageBox_AsyncPostback();
        }

        private void ShowErrorPopup()
        {
            List<string> existingUniversalIds = new List<string>();
            string header = string.Empty;
            string playerIds = string.Empty;
            string message = string.Empty;
            List<string> duplicatedUniversalIds = new List<string>();
            List<string> universalIDList = (List<string>)Session["Selected_Tour_Player"];

            if (universalIDList != null)
            {
                foreach (string universalid in universalIDList)
                {
                    if (existingUniversalIds.Contains(universalid.Trim()))
                    {
                        duplicatedUniversalIds.Add(universalid);
                    }
                }
            }

            foreach (string id in duplicatedUniversalIds)
            {
                universalIDList.Remove(id);
            }

            if (ViewState["FailedPlayer"] != null)
            {
                Dictionary<string, List<string>> failedPlayers = new Dictionary<string, List<string>>();
                failedPlayers = (Dictionary<string, List<string>>)ViewState["FailedPlayer"];
                if (failedPlayers.ContainsKey(GlobalConstants.EXCLUDED_PLAYER) && failedPlayers[GlobalConstants.EXCLUDED_PLAYER].Count > 0)
                {
                    header = Localize("WebDialogWindowCaption");
                    playerIds = String.Join(",", failedPlayers[GlobalConstants.EXCLUDED_PLAYER].ToArray());
                    message = Localize("Panel9ErrMsg");
                    ShowErrorPopup(header, playerIds, message);
                    failedPlayers.Remove(GlobalConstants.EXCLUDED_PLAYER);
                    return;
                }

                if (failedPlayers.ContainsKey(GlobalConstants.VICTIM_PLAYER) && failedPlayers[GlobalConstants.VICTIM_PLAYER].Count > 0)
                {
                    header = Localize("WdwVictimPlayerCaption");
                    playerIds = String.Join(",", failedPlayers[GlobalConstants.VICTIM_PLAYER].ToArray());
                    message = Localize("Panel10ErrMsg");
                    ShowErrorPopup(header, playerIds, message);
                    failedPlayers.Remove(GlobalConstants.VICTIM_PLAYER);
                    return;
                }

                if (duplicatedUniversalIds != null && duplicatedUniversalIds.Count > 0)
                {
                    header = Localize("PatronExitsErrMsg");
                    playerIds = String.Join(",", duplicatedUniversalIds.ToArray());
                    message = Localize("WdwduplicatePatronExtMsg");
                    ShowErrorPopup(header, playerIds, message);
                    duplicatedUniversalIds.Clear();
                    return;
                }

                if (failedPlayers.ContainsKey(GlobalConstants.OVERLAPPED_PLAYER) && failedPlayers[GlobalConstants.OVERLAPPED_PLAYER].Count > 0)
                {
                    header = Localize("WdConflictingPlayersCaption");
                    playerIds = String.Join(",", failedPlayers[GlobalConstants.OVERLAPPED_PLAYER].ToArray());
                    message = Localize("Panel11PatronMsg");
                    ShowErrorPopup(header, playerIds, message);
                    failedPlayers.Remove(GlobalConstants.OVERLAPPED_PLAYER);
                    return;
                }

                if (failedPlayers.ContainsKey(GlobalConstants.DECEASED_PLAYER) && failedPlayers[GlobalConstants.DECEASED_PLAYER].Count > 0)
                {
                    header = Localize("WdwDeceasedPlayerCaption");
                    playerIds = String.Join(",", failedPlayers[GlobalConstants.DECEASED_PLAYER].ToArray());
                    message = Localize("Panel12ErrMsg");
                    ShowErrorPopup(header, playerIds, message);
                    failedPlayers.Remove(GlobalConstants.DECEASED_PLAYER);
                    return;
                }

                if (failedPlayers.ContainsKey(GlobalConstants.ARCHIVED_PLAYER) && failedPlayers[GlobalConstants.ARCHIVED_PLAYER].Count > 0)
                {
                    header = Localize("WdwArchivedPlayerCaption");
                    playerIds = String.Join(",", failedPlayers[GlobalConstants.ARCHIVED_PLAYER].ToArray());
                    message = Localize("Panel13ErrMsg");
                    ShowErrorPopup(header, playerIds, message);
                    failedPlayers.Remove(GlobalConstants.ARCHIVED_PLAYER);
                    return;
                }
            }
        }

        private void ValidationError(bool isSuccess, string message)
        {
            if (isSuccess)
            {
                lblTourDetails.Visible = !isSuccess;
                lblTourDetails.Text = string.Empty;
            }
            else
            {
                lblTourDetails.Visible = !isSuccess;
                lblTourDetails.Text = message;
            }
        }

        /// <summary>
        /// Changes the UI after edit click.
        /// </summary>
        private void changeUIAfterEditClick()
        {
            lblError.Visible = false;
            lblError.Text = string.Empty;

            btnSave.Visible = true;
            btnCancel.Visible = true;
            btnEdit.Visible = false;

            lblMealsValue.ReadOnly = false;
            txtAdcoopValue.ReadOnly = false;
            txtOtherDebtsValue.ReadOnly = false;

            lblMealsValue.ReadOnly = false;
            lblMealsValue.BorderStyle = BorderStyle.Inset;
            lblMealsValue.BackColor = System.Drawing.Color.White;

            txtAdcoopValue.ReadOnly = false;
            txtAdcoopValue.BorderStyle = BorderStyle.Inset;
            txtAdcoopValue.BackColor = System.Drawing.Color.White;

            txtOtherDebtsValue.ReadOnly = false;
            txtOtherDebtsValue.BorderStyle = BorderStyle.Inset;
            txtOtherDebtsValue.BackColor = System.Drawing.Color.White;

            txtStartDate.ReadOnly = false;
            txtStartDate.BorderStyle = BorderStyle.Inset;
            txtStartDate.BackColor = System.Drawing.Color.White;
            //startDateCal.Visible = true;

            txtEndDate.ReadOnly = false;
            txtEndDate.BorderStyle = BorderStyle.Inset;
            txtEndDate.BackColor = System.Drawing.Color.White;
            //endDayeCal.Visible = true;

            lblArrivalTimeValue.Visible = false;
            pnlArrivalTime.Visible = true;

            lblDepartTimeValue.Visible = false;
            pnlDepartTime.Visible = true;


            btnChange.Visible = true;
            if (statusCmbBox.SelectedValue.Equals("A"))
            {
                btnChange.Enabled = false;
            }
            btnPrint.Visible = false;
            btnChangeCommission.Visible = true;

            letterTmpltCmbBox.Enabled = true;
            DdlBucket.Enabled = true;
            if (!statusCmbBox.SelectedValue.Equals("D"))
                statusCmbBox.Enabled = true;

            txtComments.Disabled = false;
            SetDatesMinMaxValue();

            string status = statusCmbBox.SelectedValue;
            LoadStatuses();
            statusCmbBox.SelectedValue = status;
        }

        /// <summary>
        /// Removes all players.
        /// </summary>
        private void RemoveAllPlayers()
        {
            try
            {
                //    var rows = grdTourDetail.Rows;
                Tour tour = FetchTourDetailsById(_tourId);
                if (tour.TourPlayerDetailsList != null && tour.TourPlayerDetailsList.Count > 0)
                //  if (rows != null && rows.Count > 0)
                {
                    //foreach (GridRecord row in rows)
                    foreach (TourPlayerDetails row in tour.TourPlayerDetailsList)
                    {
                        string playerId = row.UniversalPlayerID;
                        if (!string.IsNullOrWhiteSpace(playerId))
                        {
                            _scheduleTourDal = new ScheduledTourDAL();
                            bool isRemoved = _scheduleTourDal.RemovePlayerFromManifest(_tourId, playerId);
                        }
                    }
                    grdTourDetail.ClearDataSource();
                    grdTourDetail.DataSource = new List<TourPlayerDetails>();
                    grdTourDetail.DataBind();
                    InitializePage();
                    PopulateOffer();
                    PopulateBucketAward();
                    PopulateCompItems();
                    RefreshGridView();

                }
            }
            catch
            {

            }
            finally
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ScriptMgrhideProgressBarKey"), Localize("ScriptMgrhideProgressBarFun"), true);
            }
        }

        /// <summary>
        /// Changes the UI after save or cancel.
        /// </summary>
        private void changeUIAfterSaveOrCancel()
        {
            btnSave.Visible = false;
            btnCancel.Visible = false;
            btnEdit.Visible = true;

            lblMealsValue.ReadOnly = true;
            txtAdcoopValue.ReadOnly = true;
            txtOtherDebtsValue.ReadOnly = true;

            lblMealsValue.BorderStyle = BorderStyle.None;
            lblMealsValue.BackColor = System.Drawing.Color.Transparent;

            txtAdcoopValue.BorderStyle = BorderStyle.None;
            txtAdcoopValue.BackColor = System.Drawing.Color.Transparent;

            txtOtherDebtsValue.BorderStyle = BorderStyle.None;
            txtOtherDebtsValue.BackColor = System.Drawing.Color.Transparent;


            txtStartDate.ReadOnly = true;
            //txtStartDate.BorderStyle = BorderStyle.None;
            //txtStartDate.BackColor = System.Drawing.Color.Transparent;
            //startDateCal.Visible = false;


            txtEndDate.ReadOnly = true;
            //txtEndDate.BorderStyle = BorderStyle.None;
            //txtEndDate.BackColor = System.Drawing.Color.Transparent;
            //endDayeCal.Visible = false;

            lblArrivalTimeValue.Visible = true;
            pnlArrivalTime.Visible = false;
            lblDepartTimeValue.Visible = true;
            pnlDepartTime.Visible = false;

            btnChange.Visible = false;
            btnPrint.Visible = true;
            btnChangeCommission.Visible = false;

            txtComments.Disabled = true;
            letterTmpltCmbBox.Enabled = false;
            statusCmbBox.Enabled = false;
        }

        /// <summary>
        /// HTMLs the token.
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns></returns>
        private string HTMLToken(string input)
        {
            string output;
            output = input.Replace("<", "&lt;").Replace(">", "&gt;");
            return output;
        }

        /// <summary>
        /// Refreshes the grid view.
        /// </summary>
        private void RefreshGridView()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ScriptMgrRefreshGridKey"), Localize("ScriptMgrRefreshGridFun"), true);
        }

        /// <summary>
        /// Replaces the letter template tokens.
        /// </summary>
        /// <param name="letterTemplate">The letter template.</param>
        /// <returns></returns>
        private string ReplaceLetterTemplateTokens(string letterTemplate)
        {
            //Getting the Tour Details
            Tour tour = FetchTourDetailsById(_tourId);

            //Get the Type of Commission Strategy.
            string commissionStrategy = string.Empty;
            if (tour.TieredStrategyID != 0)
            {
                //Fetch all the associated Tiered Commissiion Detail
                _tieredCommissionDal = new TierCommissionTypeDAL();
                List<TierCommissionTypeDetail> tieredCommissionDetail = _tieredCommissionDal.GetTierCommissionTypeDetail(new TierCommissionTypeDetail
                {
                    Active = true,
                    TierCommissionTypeID = tour.TieredStrategyID
                });
                foreach (TierCommissionTypeDetail tierCommission in tieredCommissionDetail)
                {
                    commissionStrategy = commissionStrategy + "$" + Math.Round(tierCommission.MinAverageRange, 2) + "- $" + Math.Round(tierCommission.MaxAverageRange, 2) + "average coin-in $" + Math.Round(tierCommission.CommissionPerCustomer, 2) + " Commission" + Environment.NewLine;
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(lblCommisionStrategyValue.Text))
                {
                    //Show the CommissionTypoe and Amount
                    commissionStrategy = lblCommisionStrategyValue.Text + ", $" + Math.Round(tour.Amount, 2) + Localize("CommissionTxt");
                }
            }

            //Replacing Token from letterTemplate.
            letterTemplate = replaceTokenWithValue(Localize("LetterTempCurrentDate"), DateTime.Now.ToString("MM/dd/yyyy"), letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempCurrentTime"), DateTime.Now.ToString("h:mm:ss tt"), letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempOperatorName"), tour.OperatorName, letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempCarrierName"), tour.CarrierName, letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempTourStarDate"), tour.StartDate.ToString(Localize("DateFormat")).Replace('-', '/'), letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempTourEndDate"), tour.EndDate.ToString(Localize("DateFormat")).Replace('-', '/'), letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempTourArrivalTime"), String.Format("{0:h:mm tt}", new DateTime(tour.TourArrival.Ticks)), letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempTourDepartTime"), String.Format("{0:h:mm tt}", new DateTime(tour.TourDepart.Ticks)), letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempManifestCount"), tour.PassengersEnrolled.ToString(), letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempCommissionStrategy"), commissionStrategy, letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempConfirmation#"), tour.ConfirmationNumber.ToString(), letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempOperatorAddress"), tour.OperatorAddress, letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempCarrierAddress"), tour.CarrierAddress, letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempOperatorContact"), tour.OperatorContact, letterTemplate);
            letterTemplate = replaceTokenWithValue(Localize("LetterTempCarrierContact"), tour.CarrierContact, letterTemplate);

            return letterTemplate;

        }

        /// <summary>
        /// Replaces the token with value.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <param name="value">The value.</param>
        /// <param name="letterTemplate">The letter template.</param>
        /// <returns></returns>
        private string replaceTokenWithValue(string token, string value, string letterTemplate)
        {
            letterTemplate = letterTemplate.Replace(token, value);
            return letterTemplate;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Confirms that an <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control is rendered for the specified ASP.NET server control at run time.
        /// </summary>
        /// <param name="control">The ASP.NET server control that is required in the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control.</param>
        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
               server control at run time. */
        }

        /// <summary>
        /// Exports to PDF.
        /// </summary>
        /// <param name="ds">The ds.</param>
        public void ExportToPdf(DataSet ds)
        {
            Response.ContentType = Localize("ExportToPdfFileName");
            Response.AddHeader(Localize("ExportToPdfKey"), Localize("ExportToPdfValue"));
            Response.Cache.SetCacheability(HttpCacheability.NoCache);

            using (Document document = new Document())
            {
                //PdfWriter writer = PdfWriter.GetInstance(document, new FileStream("c://sample.pdf", FileMode.Create));
                document.SetPageSize(iTextSharp.text.PageSize.LEGAL); // for vertical layout 
                                                                      //document.SetPageSize(iTextSharp.text.PageSize.A4.Rotate()); // for horizontal layout
                using (PdfWriter writer = PdfWriter.GetInstance(document, Response.OutputStream))
                {
                    document.Open();
                    iTextSharp.text.Font font10 = iTextSharp.text.FontFactory.GetFont(FontFactory.HELVETICA, 8);

                    string imageURL = Localize("ExportToPdImgPath");
                    string path = HttpContext.Current.Server.MapPath(imageURL);

                    iTextSharp.text.Image png = iTextSharp.text.Image.GetInstance(path);
                    //Resize image depend upon your need
                    png.ScaleToFit(140f, 120f);
                    //Give space before image
                    png.SpacingBefore = 10f;
                    //Give some space after the image
                    png.SpacingAfter = 1f;
                    png.Alignment = Element.ALIGN_CENTER;


                    DataTable dtCommon = ds.Tables[0];
                    Phrase p = new Phrase();
                    p.Font = font10;

                    PdfPTable tableCommon = new PdfPTable(2);
                    float[] widthsCommon = new float[] { 4f, 4f };

                    tableCommon.SetWidths(widthsCommon);

                    tableCommon.WidthPercentage = 25;
                    PdfPCell cellCommon = new PdfPCell(new Phrase(Localize("ManifestCommonTxt")));

                    cellCommon.Colspan = 2;

                    foreach (System.Data.DataRow r in dtCommon.Rows)
                    {
                        tableCommon.AddCell(new Phrase(r[0].ToString(), font10));
                        tableCommon.AddCell(new Phrase(r[2].ToString(), font10));
                    }
                    tableCommon.HorizontalAlignment = 0;

                    DataTable dt = ds.Tables[1];
                    PdfPTable table = new PdfPTable(dt.Columns.Count);
                    float[] widths = new float[] { 4f, 4f, 4f, 4f, 4f, 4f, 4f, 4f, 4f, 4f, 4f, 4f, 4f };

                    table.SetWidths(widths);

                    table.WidthPercentage = 100;
                    PdfPCell cell = new PdfPCell(new Phrase("Manifest"));

                    cell.Colspan = dt.Columns.Count;

                    foreach (System.Data.DataColumn c in dt.Columns)
                    {
                        table.AddCell(new Phrase(c.ColumnName, font10));
                    }

                    foreach (System.Data.DataRow r in dt.Rows)
                    {

                        table.AddCell(new Phrase(r[0].ToString(), font10));
                        table.AddCell(new Phrase(r[1].ToString(), font10));
                        table.AddCell(new Phrase(r[2].ToString(), font10));
                        table.AddCell(new Phrase(r[3].ToString(), font10));
                        table.AddCell(new Phrase(r[4].ToString(), font10));
                        table.AddCell(new Phrase(r[5].ToString(), font10));
                        table.AddCell(new Phrase(r[6].ToString(), font10));
                        table.AddCell(new Phrase(r[7].ToString(), font10));
                        table.AddCell(new Phrase(r[8].ToString(), font10));
                        table.AddCell(new Phrase(r[9].ToString(), font10));
                        table.AddCell(new Phrase(r[10].ToString(), font10));
                        table.AddCell(new Phrase(r[11].ToString(), font10));
                        table.AddCell(new Phrase(r[12].ToString(), font10));

                    }



                    DataTable dtNotes = ds.Tables[2];

                    PdfPTable tableNotes = new PdfPTable(2);
                    float[] widthsNotes = new float[] { 4f, 4f };

                    tableNotes.SetWidths(widthsNotes);

                    tableNotes.WidthPercentage = 25;
                    PdfPCell cellNotes = new PdfPCell(new Phrase(Localize("ManifestNotesTxt")));

                    cellNotes.Colspan = 2;

                    foreach (System.Data.DataRow r in dtNotes.Rows)
                    {
                        tableNotes.AddCell(new Phrase(r[0].ToString(), font10));
                        tableNotes.AddCell(new Phrase(r[1].ToString(), font10));
                    }
                    tableNotes.HorizontalAlignment = 0;

                    DataTable dtDefinitions = ds.Tables[3];

                    PdfPTable tableDefinitions = new PdfPTable(2);
                    float[] widthsDef = new float[] { 4f, 4f };

                    tableDefinitions.SetWidths(widthsNotes);

                    tableDefinitions.WidthPercentage = 25;
                    PdfPCell cellDef = new PdfPCell(new Phrase(Localize("ManifestDefTxt")));

                    cellDef.Colspan = 2;

                    foreach (System.Data.DataRow r in dtDefinitions.Rows)
                    {
                        tableDefinitions.AddCell(new Phrase(r[0].ToString(), font10));
                        tableDefinitions.AddCell(new Phrase(r[1].ToString(), font10));
                    }
                    tableDefinitions.HorizontalAlignment = 0;


                    document.Add(png);
                    document.Add(new Paragraph("\n\n"));
                    document.Add(tableCommon);
                    document.Add(new Paragraph("\n\n"));
                    document.Add(table);
                    document.Add(new Paragraph("\n\n"));
                    document.Add(tableNotes);
                    document.Add(new Paragraph("\n"));
                    document.Add(tableDefinitions);
                    document.Close();
                    Response.Write(document);
                    Response.End();
                }
            }
        }

        #endregion

        /// <summary>
        /// Saves the tour details.
        /// </summary>
        /// <returns></returns>
        private bool SaveTourDetails()
        {
            try
            {


                if (IsStartTimeEmpty())
                {
                    lblTourDetails.Visible = true;
                    lblTourDetails.Text = Localize("lblTourDetailsArrTmErrMsg");
                    return false;
                }

                if (IsENdTimeEmpty())
                {
                    lblTourDetails.Visible = true;
                    lblTourDetails.Text = Localize("lblTourDetailsTimeErrMsg");
                    return false;
                }

                bool isStatusCmbValid = IsStatusCmbBoxValueValid();
                if (isStatusCmbValid == false)
                {
                    return false;
                }

                if (!IsStartDateEndDateValid())
                {
                    lblTourDetails.Visible = true;
                    lblTourDetails.Text = Localize("lblTourEndDateErrMsg");
                    return false;
                }

                lblTourDetails.Visible = false;
                lblTourDetails.Text = "";
                changeUIAfterSaveOrCancel();

                Tour updatedTour = GetUpdatedTourDetails();
                _scheduleTourDal = new ScheduledTourDAL();
                _scheduleTourDal.UpdateTourDetails(updatedTour);

                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return false;
            }
        }

        private void BindBucketViews(Tour tourDetail)
        {
            try
            {
                DdlBucket.Items.Insert(0, new System.Web.UI.WebControls.ListItem() { Text = Localize("SelectBucketTxt"), Value = "0" });
                long compItemId = 0;
                int buketViewId = 0;
                if (tourDetail.Benefits != null)
                {
                    if (tourDetail.Benefits.Any(o => o.BenefitType.Equals('C')))
                    {
                        compItemId = tourDetail.Benefits.FirstOrDefault(o => o.BenefitType.Equals('C')).BenefitId;
                        buketViewId = tourDetail.Benefits.FirstOrDefault(o => o.BenefitType.Equals('C')).BucketViewID;
                        hdnCompItemId.Value = compItemId.ToString();

                        _scheduleTourDal = new ScheduledTourDAL();
                        var bucketViewIds = _scheduleTourDal.GetBucketViewIdForCompItems(compItemId);
                        List<BucketViewInfo> bucketViewInfos = new List<BucketViewInfo>();
                        if (bucketViewIds.Any())
                        {
                            bucketViewIds[compItemId].ForEach(b =>
                            {
                                bucketViewInfos.Add(BucketViewCollection.FirstOrDefault(f => f.Id.Equals(b)));
                            });

                            bucketViewInfos = BucketViewsHelper.Instance().FilterOutPointInTimeBucketViews(bucketViewInfos, BucketInfoCollection);
                            bucketViewInfos = BucketViewsHelper.Instance().FilterBucketViewsWithExpiredRedeemTimeBuckets(bucketViewInfos, BucketInfoCollection);
                            DdlBucket.DataSource = bucketViewInfos;
                            if (buketViewId > 0)
                            {
                                DdlBucket.SelectedValue = buketViewId.ToString();
                            }
                            
                            DdlBucket.DataTextField = "DisplayName";
                            DdlBucket.DataValueField = "Id";
                            DdlBucket.DataBind();
                        }
                    }
                }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private int GetADGroupsId()
        {
            int adGroupId = 0;
            List<ActiveDirectoryGroupInfo> adGroupList = this.GetADGroupIdDetails();
            if (adGroupList != null && adGroupList.Any())
            {
                string[] ADsGroupList = _objSessionInfo.ADGroups.TrimEnd(',').Split(',');
                foreach (string AdGroup in ADsGroupList)
                {
                    var adGroup = adGroupList.Where(x => x.GroupName == AdGroup).FirstOrDefault();
                    if (adGroup != null)
                    {
                        adGroupId = Convert.ToInt32(adGroup.GroupId);
                        break;
                    }
                }

            }
            return adGroupId;
        }

        private List<long> GetADGroupsIds()
        {
            List<long> adGroupIds = new List<long>();
            List<ActiveDirectoryGroupInfo> adGroupList = this.GetADGroupIdDetails();
            if (adGroupList != null && adGroupList.Any())
            {
                var adGroupNames = _objSessionInfo.ADGroups.TrimEnd(',').Split(',');
                adGroupIds.AddRange(adGroupList.Where(x => adGroupNames.Any(y => y.Equals(x.GroupName))).Select(z => z.GroupId).ToList<long>());
            }

            return adGroupIds;
        }

        private List<ActiveDirectoryGroupInfo> GetADGroupIdDetails()
        {
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            _objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
            if (_objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (_objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session[LOGIN_PROPERTIES];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (_objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = _objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            return adGroupList;
        }

        protected void ucMessage_Proceed(object sender, EventArgs e)
        {
            ShowErrorPopup();
        }

        protected void btnAddRemoveGroup_Click(object sender, EventArgs e)
        {
            var groupIds = new List<int>();
            IEnumerable<GroupMasterBenefits> benefits = ApiHelper.RestApiAccess.GetMasterBenefits()?.FindAll(x => x.Active);

            GroupFilter groupFilter = new GroupFilter
            {
                OtherBenefitTypeId = _tourId,
                BenefitId = benefits?.FirstOrDefault(x => x.BenefitName.Equals("Transportation Management", StringComparison.OrdinalIgnoreCase)).BenefitID
            };

            var selectedGroups = ApiHelper.RestApiAccess.GetGroups(groupFilter);

            if (selectedGroups.Any())
            {
                foreach (var group in selectedGroups)
                {
                    groupIds.Add(group.GroupMasterID);
                }
            }
            uc_GroupSearchView.StartDate = _tourStartdate;
            uc_GroupSearchView.EndDate = _tourEndDate;
            uc_GroupSearchView.GroupMasterIds = groupIds;
            uc_GroupSearchView.SelectedGroups.Clear();
            uc_GroupSearchView.ResetGroupSearch();
            uc_GroupSearchView.ResetGridPageIndex();
            uc_GroupSearchView.btnSearchResult_Click(null, null);

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchGroupSearchPopup", "LaunchGroupSearchPopup('Add/Remove Groups');", true);


        }

        protected void btnCancelGroupPopup_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divGroupSearchPopup');", true);

        }

        protected void btnSelect_Click(object sender, EventArgs e)

        {
            List<GroupMasterBenefits> masterBenefits = ApiHelper.RestApiAccess.GetMasterBenefits();
            var benfitID = masterBenefits?.FirstOrDefault(x => x.BenefitName.Equals("Transportation Management", StringComparison.InvariantCultureIgnoreCase))?.BenefitID;
            if (benfitID != null)
            {
                DoormanListDAL dal = new DoormanListDAL();

                GroupOptionBenefitRequest groupOptionBenefitRequest = new GroupOptionBenefitRequest();
                groupOptionBenefitRequest.BenefitDateTime = DateTime.Now;
                groupOptionBenefitRequest.GroupBenefits = new List<GroupBenefit>() { new GroupBenefit()
                    {
                        BenefitID = benfitID.Value,
                        OtherBenefitTypeID = _tourId
                    }};
                var userId = Convert.ToInt32(Session["LoginUserId"]);
                List<GroupModel> selectedGroups = uc_GroupSearchView.SelectedGroups.Where(x => x.Active).DistinctBy(x => x.GroupMasterID).ToList();
                dal.UpdateDoormanGroups(groupOptionBenefitRequest, selectedGroups, userId);
                var selectedGroupIds = selectedGroups.Select(x => x.GroupMasterID).ToList();
                AddGroupsToTour(selectedGroupIds, _tourId, userId, null);
                InitializePage();

            }

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divGroupSearchPopup');", true);

        }
        private bool AddGroupsToTour(List<int> groupMasterIds, long tourId, int userId, long? menuId)
        {
            _scheduleTourDal = new ScheduledTourDAL();
            return _scheduleTourDal.AddGroupsToTour(groupMasterIds, tourId, userId, menuId);

        }
    }
    /// <summary>
    /// 
    /// </summary>
    public static class TimeSpanHelper
    {
        /// <summary>
        /// To the time span.
        /// </summary>
        /// <param name="timeString">The time string.</param>
        /// <returns></returns>
        public static TimeSpan ToTimeSpan(this string timeString)
        {
            try
            {
                var dt = DateTime.ParseExact(timeString, "H:mm tt", System.Globalization.CultureInfo.InvariantCulture);
                return dt.TimeOfDay;
            }
            catch
            {
                return new TimeSpan();
            }
        }
    }
}

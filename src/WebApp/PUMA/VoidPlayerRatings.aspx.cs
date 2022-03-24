using BUSINESS.Manager;
using Entity;
using HA.Flex.DAL;
using HA.HALo.Common.Business.System.Common;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using Infragistics.Web.UI.LayoutControls;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oasis.Loyalty.Common.Shared.Enum;
using Oasis.Loyalty.Common.Shared.Entity;
using ATI.Oasis.Loyalty.Common.Business.Manager.Class;
using ATI.Oasis.Loyalty.Common.Business.Manager.Interface;

namespace HA.HALo.WebApp
{
    public partial class VoidPlayerRatings : System.Web.UI.Page
    {
        #region Variable Declaration
        private readonly VoidPlayerRatingManager objVoidPlayerRatingManager = new VoidPlayerRatingManager();
        SessionInfo objGetSessionInfo;
        protected GroupPermissionInfo objGroupPermission;
        string PlayerID = null;
        long? PropertyID = null;
        string FromDate = null;
        string ToDate = null;
        long? RatingTypeId = null;
        protected DataRow PlayerRatingRow;
        IExclusionManager _exclusionManager;
        long _propertyId = 0;
        #endregion

        #region Constants
        private const string UNIVERSAL_PLAYER_ID = "RatingVoidUniversalPlayerId";
        private const string VOID_PERMISSION_ERROR = "User does not have permissions to use this function.";
        private const string HEADER = "Void Rating";
        private const string VOID_RATING_CONFIRMATION = "Are you sure you want to Void Rating ?";
        private const string DEFAULT_PROP = "DefaultProp";
        #endregion

        #region Override Pop up
        protected void ucOverride_OnOK(object sender, OverrideEventArgs e)
        {
            try
            {

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "VoidPlayerRatings", "doTimerSync();", true);
                long propertyID = 0;
                string propcode = "";
                if (Session["DefaultProp"] != null)
                {
                    PropertyDetailManager propertyDetailManager = new PropertyDetailManager();
                    propertyID = Convert.ToInt64(Session["DefaultProp"]);
                    DataSet ds = propertyDetailManager.GetPropertyByPropID(propertyID);
                    propcode = ds.Tables[0].Rows[0][5].ToString();
                }
                long transactionId = 0;
                long RatingId = Convert.ToInt64(Session["RatingId"]);
                string strUserName = Convert.ToString(objGetSessionInfo.LoginName);
                transactionId = objVoidPlayerRatingManager.VoidRating(RatingId, strUserName);
                string UniversalPlayerId = Convert.ToString(Session["RatingVoidUniversalPlayerId"]);
                long PlayerId = objVoidPlayerRatingManager.GetPlayerID(UniversalPlayerId);
                FormDAL.InsertOverridingLog(Request.UserHostAddress, e.comment, strUserName, strUserName, RatingId.ToString(), "", PlayerId, propertyID, OverRideType.VoidRating, strUserName, transactionId, e.reasonID, e.passEntered);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "VoidPlayerRatings", "dvProgressHide();", true);
                wdgOverride.WindowState = DialogWindowState.Hidden;
                if (transactionId > 0)
                {
                    lblsuccessText.Text = "Rating Voided Successfully";
                }
                else
                {
                    lblsuccessText.Text = "An error has occurred, Please try again";
                }
                wdgSuccessPopup.Header.CaptionText = "CONFIRMATION";
                wdgSuccessPopup.WindowState = DialogWindowState.Normal;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DoOverrideAction", this.GetType().Name, ex.Message);
            }
        }
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            wdgSuccessPopup.WindowState = DialogWindowState.Hidden;
            string PlayerId = Convert.ToString(Session["RatingVoidUniversalPlayerId"]);
            long PropertyId = Session["RatingVoidPropertyId"] != null ? Convert.ToInt64(Session["RatingVoidPropertyId"]) : 0;
            string FromDate = (Session["RatingVoidFromDate"] != null) ? Convert.ToString(Session["RatingVoidFromDate"]) : string.Empty;
            string Todate = (Session["RatingVoidToDate"] != null) ? Convert.ToString(Session["RatingVoidToDate"]) : string.Empty;

            BindPlayerRating();

        }
        protected void ucOverride_OnCancel(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), "VoidPlayerRatings", "hideMask();", true);
            ucOverride.OverrideTypeID = (long)OverRideType.VoidRating;
            wdgOverride.WindowState = DialogWindowState.Hidden;
            Session["RatingId"] = null;
        }
        #endregion

        #region Page Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {

            objGetSessionInfo = new SessionInfo();
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");

            if (Session["UserSessionData"] != null)
            {
                objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
            }
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (Session[DEFAULT_PROP] != null)
            {
                _propertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
            }
            if (!objGroupPermission.VPR_VIEWVOIDPLAYERRATING)
            {
                lblMainpermission.Text = "User does not have permissions to use this function";
                wdgUserPermissionMainPopup.WindowState = DialogWindowState.Normal;
                return;
            }


            if (!Page.IsPostBack)
            {
                Session["VoidRatingDataSet"] = new List<VoidPlayerRating>();
                BindProperty();
                BindRatingTypes();
                Session["DataEmpty"] = null;
                grdVoidRating.DataSource = Session["VoidRatingDataSet"];
                grdVoidRating.DataBind();
            }



        }
        /// <summary>
        /// Handles the ColumnSorted event of the Sorting control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SortingEventArgs"/> instance containing the event data.</param>
        protected void Sorting_ColumnSorted(object sender, SortingEventArgs e)
        {
            BindVoidPlayerRating();
        }
        /// <summary>
        /// Binds the void player rating.
        /// </summary>
        private void BindVoidPlayerRating()
        {
            List<VoidPlayerRating> ratingDetail = new List<VoidPlayerRating>();

            try
            {
                if (!string.IsNullOrEmpty(txtPlayerID.Text))
                {
                    string uvPlayerID = string.Empty, externalPlayerID = string.Empty;
                    uvPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtPlayerID.Text.Trim(), out externalPlayerID);
                    txtPlayerID.Text = Utitlity.StringModifier.DisplayPlayerID(uvPlayerID, externalPlayerID);

                    Session["RatingVoidUniversalPlayerId"] = PlayerID = uvPlayerID;
                }
                if (ddlPropertyID.SelectedIndex != 0)
                    Session["RatingVoidPropertyId"] = PropertyID = Convert.ToInt64(ddlPropertyID.SelectedValue);

                Session["RatingTypeId"] = RatingTypeId = Convert.ToInt64(ddlRatingType.SelectedValue);
                if (!string.IsNullOrEmpty(txtFromDate.Text))
                    Session["RatingVoidFromDate"] = FromDate = txtFromDate.Text;
                if (!string.IsNullOrEmpty(txtToDate.Text))
                    Session["RatingVoidToDate"] = ToDate = txtToDate.Text;

                ratingDetail = objVoidPlayerRatingManager.GetVoidPlayerRating(PlayerID, PropertyID, RatingTypeId, FromDate, ToDate);

                Session["VoidRatingDataSet"] = ratingDetail;
                grdVoidRating.Rows.Clear();
                grdVoidRating.Behaviors.Filtering.ClearBehaviorColumnInfo();
                grdVoidRating.Behaviors.Filtering.ApplyFilter();
                grdVoidRating.DataSource = new List<VoidPlayerRating>(); // Bind to an empty list
                grdVoidRating.DataBind();
                grdVoidRating.EmptyRowsTemplate = new CustomNoRowsTemplate();
                grdVoidRating.DataSource = Session["VoidRatingDataSet"];
                if (ratingDetail.Count() == 0)
                {
                    Session["DataEmpty"] = true;
                }
                grdVoidRating.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindVoidPlayerRating", "VoidPlayerRatings", ex.Message);
            }
        }
        /// <summary>
        /// Handles the Click event of the btnClear control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearAllControls();
        }
        /// <summary>
        /// Handles the Click event of the btnView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                long RatingId = Convert.ToInt64((sender as Button).CommandArgument);
                Session["RatingId"] = RatingId;
                DataSet RatingDetails = objVoidPlayerRatingManager.BindRatingDetailsByRatingId(RatingId);
                if (RatingDetails.Tables[0].Rows.Count > 0)
                {

                    var details = JsonConvert.SerializeObject(RatingDetails.Tables[0].Rows[0]);

                    ScriptManager.RegisterStartupScript(Page, GetType(), "VoidPlayerRatings", "PopulatePopUp(" + details + ");", true);
                }
                else
                {
                    lblsuccessText.Text = "Rating Detail for Player not found";
                    wdgSuccessPopup.Header.CaptionText = "CONFIRMATION";
                    wdgSuccessPopup.WindowState = DialogWindowState.Normal;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnView_Click", "VoidPlayerRatings", ex.Message);
            }
        }
        /// <summary>
        /// Handles the Click event of the btnSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            if (Validate())
            {
                BindVoidPlayerRating();

            }
            else
            {

                Session["DataEmpty"] = null;
                grdVoidRating.DataSource = new List<VoidPlayerRating>();
                grdVoidRating.DataBind();

            }

        }
        /// <summary>
        /// Handles the PageIndexChanged event of the grdVoidRating control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PagingEventArgs"/> instance containing the event data.</param>
        protected void grdVoidRating_PageIndexChanged(object sender, PagingEventArgs e)
        {
            grdVoidRating.DataSource = Session["VoidRatingDataSet"];
        }
        /// <summary>
        /// Handles the DataFiltering event of the grdVoidRating control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilteringEventArgs"/> instance containing the event data.</param>
        protected void grdVoidRating_DataFiltering(object sender, FilteringEventArgs e)
        {
            grdVoidRating.DataSource = Session["VoidRatingDataSet"];
        }
        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlDateRange control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlDateRange_SelectedIndexChanged(object sender, EventArgs e)
        {


        }
        
        /// <summary>
        /// Handles the Click event of the btnVoidRating control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidRating_Click(object sender, EventArgs e)
        {
            //bool isDap = false;
            bool isMerge = false;
            bool isDeceased = false;
            Common.Shared.UC_PL_Player player;
            PlayerBLL playerBll = new PlayerBLL();
            PlayerManager playerManager = new PlayerManager();
            MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
            PlayerRestriction playerRestriction = new Oasis.Loyalty.Common.Shared.Entity.PlayerRestriction();

            string universalPlayerId = Session[UNIVERSAL_PLAYER_ID].ToString();

            if (!objGroupPermission.VPR_ADDVOIDPLAYERRATING)
            {
                lblpermission.Text = VOID_PERMISSION_ERROR;
                wdgUserPermissionPopup.WindowState = DialogWindowState.Normal;
            }
            else
            {
                player = playerBll.GetPlayerWithUniversalPlayer(universalPlayerId);
                if (player != null && player.PlayerID > 0)
                {
                    playerRestriction = PlayerRestriction(player.PlayerID, _propertyId, Restrictions.VoidPatronRating, objGroupPermission.DAPOVERRIDE);
                    isDeceased = playerManager.PlayerDeceased(player.PlayerID);
                    isMerge = objMergeInquiryMgr.IsPlayerMergeVictim(player.PlayerID);
                }

                if (playerRestriction.IsRestricted || isMerge || isDeceased)
                {
                    ShowInactivePlayerModal(playerRestriction, isMerge, isDeceased, HEADER);
                }
                else
                {
                    lblconfirmText.Text = VOID_RATING_CONFIRMATION;
                    wdgConfiramationPopup.WindowState = DialogWindowState.Normal;
                }
            }
        }

        /// <summary>
        /// Binds the rating types.
        /// </summary>
        protected void BindRatingTypes()
        {
            List<LookupInfo> stList = objVoidPlayerRatingManager.GetRatingTypeList();
            stList = stList.Where(u => u.Name == "Tables").ToList();
            ddlRatingType.DataSource = stList;
            ddlRatingType.DataTextField = "Name";
            ddlRatingType.DataValueField = "ID";
            ddlRatingType.DataBind();


        }
        /// <summary>
        /// Handles the Click event of the btnOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOk_Click(object sender, EventArgs e)
        {
            wdgConfiramationPopup.WindowState = DialogWindowState.Hidden;
            ucOverride.OverrideTypeID = (long)OverRideType.VoidRating;
            if (ucOverride.ShowUI)
            {
                wdgOverride.WindowState = DialogWindowState.Normal;
            }

        }
        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {

            wdgConfiramationPopup.WindowState = DialogWindowState.Hidden;

        }
        /// <summary>
        /// Handles the Click event of the btnPermission control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPermission_Click(object sender, EventArgs e)
        {
            wdgUserPermissionPopup.WindowState = DialogWindowState.Hidden;
            BindPlayerRating();

        }
        /// <summary>
        /// Handles the Click event of the btnMainPermission control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnMainPermission_Click(object sender, EventArgs e)
        {
            wdgUserPermissionMainPopup.WindowState = DialogWindowState.Hidden;
            Response.Redirect("Home.aspx");

        }
        #endregion

        #region Private Method Declarations
        private void BindPlayerRating()
        {
            if (Session["RatingVoidUniversalPlayerId"] != null)
            {
                PlayerID = txtPlayerID.Text = Convert.ToString(Session["RatingVoidUniversalPlayerId"]);
            }

            if (Session["RatingVoidPropertyId"] != null)
            {
                PropertyID = ddlPropertyID.SelectedIndex = Convert.ToInt32(Session["RatingVoidPropertyId"]);

            }
            if (Session["RatingVoidFromDate"] != null)
            {
                FromDate = txtFromDate.Text = Convert.ToString(Session["RatingVoidFromDate"]);
            }
            if (Session["RatingVoidToDate"] != null)
            {
                ToDate = txtToDate.Text = Convert.ToString(Session["RatingVoidToDate"]);
            }
            if (Session["RatingTypeId"] != null)
            {
                RatingTypeId = Convert.ToInt64(Session["RatingTypeId"]);
            }

            List<VoidPlayerRating> ratingDetail = new List<VoidPlayerRating>();
            ratingDetail = objVoidPlayerRatingManager.GetVoidPlayerRating(PlayerID, PropertyID, RatingTypeId, FromDate, ToDate);
            Session["VoidRatingDataSet"] = ratingDetail;
            grdVoidRating.Rows.Clear();
            grdVoidRating.Behaviors.Filtering.ClearBehaviorColumnInfo();
            grdVoidRating.Behaviors.Filtering.ApplyFilter();
            grdVoidRating.DataSource = new List<VoidPlayerRating>(); // Bind to an empty list
            grdVoidRating.DataBind();
            grdVoidRating.EmptyRowsTemplate = new CustomNoRowsTemplate();
            grdVoidRating.DataSource = Session["VoidRatingDataSet"];
            if (ratingDetail.Count() == 0)
            {
                Session["DataEmpty"] = true;
            }
            grdVoidRating.DataBind();

        }
        private new bool Validate()
        {
            string format = "M/d/yyyy";
            DateTime FromDate;
            DateTime ToDate;


            if (txtPlayerID.Text == string.Empty)
            {
                lblMessage.Text = "Universal Player Id is required";
                Session["DataEmpty"] = null;
                grdVoidRating.DataSource = new List<VoidPlayerRating>();
                grdVoidRating.DataBind();

                return false;
            }


            if (((txtPlayerID.Text.Trim()).Length > 11) || ((txtPlayerID.Text.Trim()).Length < 9))
            {
                lblMessage.Text = "Universal Player ID should be 9 or 11 digit";
                Session["DataEmpty"] = null;
                grdVoidRating.DataSource = new List<VoidPlayerRating>();
                grdVoidRating.DataBind();

                return false;
            }
            long PlayerExists = objVoidPlayerRatingManager.GetPlayerID(txtPlayerID.Text);
            if (PlayerExists == 0)
            {
                lblMessage.Text = "Invalid Player or Player not found";
                Session["DataEmpty"] = null;
                grdVoidRating.DataSource = new List<VoidPlayerRating>();
                grdVoidRating.DataBind();

                return false;
            }

            if (txtFromDate.Text != string.Empty)
            {
                if (!DateTime.TryParseExact(txtFromDate.Text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out FromDate))
                {
                    lblMessage.Text = "Start Date is Invalid.";
                    Session["DataEmpty"] = null;
                    grdVoidRating.DataSource = new List<VoidPlayerRating>();
                    grdVoidRating.DataBind();
                    return false;
                }
            }
            else
            {
                FromDate = DateTime.MinValue;
            }
            if (txtToDate.Text != string.Empty)
            {
                if (!DateTime.TryParseExact(txtToDate.Text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out ToDate))
                {
                    lblMessage.Text = "End Date is Invalid.";
                    Session["DataEmpty"] = null;
                    grdVoidRating.DataSource = new List<VoidPlayerRating>();
                    grdVoidRating.DataBind();
                    return false;
                }
            }
            else
            {
                ToDate = DateTime.MaxValue;
            }
            if (FromDate > ToDate)
            {
                lblMessage.Text = "Start Date should be less than End Date";
                Session["DataEmpty"] = null;
                grdVoidRating.DataSource = new List<VoidPlayerRating>();
                grdVoidRating.DataBind();

                return false;
            }


            return true;
        }
        private void ClearAllControls()
        {
            txtPlayerID.Text = string.Empty;
            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
            ddlRatingType.SelectedIndex = 0;
            ddlPropertyID.SelectedIndex = 0;

            Session["RatingVoidUniversalPlayerId"] = null;
            Session["RatingVoidPropertyId"] = null;
            Session["RatingVoidFromDate"] = null;
            Session["RatingVoidToDate"] = null;
            Session["isChange"] = false;
            lblMessage.Text = string.Empty;
            Session["DataEmpty"] = null;
            grdVoidRating.DataSource = new List<VoidPlayerRating>();
            grdVoidRating.DataBind();



        }
        private void BindProperty()
        {
            try
            {
                List<Property> lstProperty = new List<Property>();
                lstProperty = objVoidPlayerRatingManager.GetAllProperties(true);
                if (lstProperty != null && lstProperty.Count() > 0)
                {
                    ddlPropertyID.DataTextField = "PropertyName";
                    ddlPropertyID.DataValueField = "PropertyID";
                    ddlPropertyID.DataSource = lstProperty;
                    ddlPropertyID.DataBind();
                }
                ddlPropertyID.Items.Insert(0, new ListItem("All", "All"));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("bindProperty", "VoidPlayerRating", ex.Message);
            }
        }
        #endregion

        #region Custom Empty Row Templates
        private class CustomErrorTemplate : ITemplate
        {
            #region ITemplate Members
            public void InstantiateIn(Control container)
            {
                System.Web.UI.WebControls.Label label1 = new System.Web.UI.WebControls.Label();
                label1.Text = "An operation has failed in WebDataGrid. The reason is provided: ";
                label1.ID = "Msglbl";
                container.Controls.Add(label1);
            }
            #endregion
        }

        private class CustomEmptyRowsTemplate : ITemplate
        {
            public void InstantiateIn(Control container)
            {
                Label label1 = new Label();
                label1.Text = "";
                label1.ID = "EmptyRowLabel1";

                container.Controls.Add(label1);
            }
        }

        private class CustomNoRowsTemplate : ITemplate
        {
            public void InstantiateIn(Control container)
            {
                Label label1 = new Label();
                label1.Text = "No Data Found";
                label1.ID = "CustomNoRowsTemplateLabel";
                container.Controls.Add(label1);
            }
        }
        #endregion

        #region Restrictions
        /// <summary>
        /// Players the restriction.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="overrideRestriction">if set to <c>true</c> [override restriction].</param>
        /// <returns></returns>
        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(Common.Shared.GlobalConstants.HALOCoreCnnString);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        /// <summary>
        /// Shows the inactive player modal.
        /// </summary>
        /// <param name="playerRestriction">The player restriction.</param>
        /// <param name="merged">if set to <c>true</c> [merged].</param>
        /// <param name="deceased">if set to <c>true</c> [deceased].</param>
        /// <param name="header">The header.</param>
        private void ShowInactivePlayerModal(PlayerRestriction playerRestriction, bool merged, bool deceased, string header)
        {
            string message = string.Empty;
            if (merged || deceased)
            {
                message = Common.Shared.GlobalConstants.FUNCTIONNOTALLOWED;
            }
            else if (playerRestriction.IsRestricted)
            {
                message = string.Format(Common.Shared.GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
            }
            message = message.Replace(Common.Shared.GlobalConstants.SINGLE_QUOTE, Common.Shared.GlobalConstants.REPLACE_SINGLE_QUOTE);
            string method = "CloseVoidPopup();" + string.Format(Common.Shared.GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, header, message);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), header, method, true);
        } 
        #endregion
    }
}
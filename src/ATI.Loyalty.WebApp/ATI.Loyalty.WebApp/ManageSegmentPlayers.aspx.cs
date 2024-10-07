using System;
using System.Linq;
using System.Web.UI;
using BUSINESS.Manager;
using System.Data;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using Infragistics.Web.UI.ListControls;
using System.Text.RegularExpressions;
using ListItem = System.Web.UI.WebControls.ListItem;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageSegmentPlayers : BasePage
    {
        #region Members
        private const string DEFAULT_PROP = "DefaultProp";
        private CampaignManagementManager manager = new CampaignManagementManager();
        private SessionInfo objSessionInfo = new SessionInfo();
        private PlyersOffer objPlyers = new PlyersOffer();
        private GroupPermissionInfo _objGroupPermission;
        private long CampaignID = 0;
        private long SegmentID = 0;

        private const string SELECTED_PLAYER = "SelectedPlayer";
        private const string STATUS = "status";
        private const string PLAYER_OFFER_ID = "PlayerOfferID";
        private const string SUCCESS_MESSAGE = "SuccessMessage";
        private const string UNI_PLAYER_ID = "UniversalPlayerID";
        private const string SID = "sid";
        private const string CID = "cid";
        private const string OFFER_NAME = "OfferName";
        private string _status
        {
            get { return (string)ViewState[STATUS]; }
            set { ViewState[STATUS] = value; }
        }
        private long PlayerOfferID
        {
            get { return (long)ViewState[PLAYER_OFFER_ID]; }
            set { ViewState[PLAYER_OFFER_ID] = value; }
        }
        IExclusionManager _exclusionManager;
        #endregion

        #region Page Load Events

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.USERSESSIONDATA] == null)
                Response.Redirect("Login.aspx");

            if (Session[GlobalConstants.USERSESSIONDATA] != null)
            {
                objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
            }
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
                _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];

            ucMessage.Visible = false;
            if (this.ValidatePageOnInitialization("VIEWSEGMENTPLAYER", "VIEW SEGMENT PLAYER", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
            {
                ucMessage.Visible = true;
                if (!_objGroupPermission.UPDATECAMPAIGN || !_objGroupPermission.UPDATESEGMENTPLAYER)
                {
                    btnSave.Enabled = false;
                    lnkAddNewPlayers.Enabled = false;
                }

                lblPlayerErrorMsg.Text = string.Empty;
                if (!Page.IsPostBack)
                {
                    ViewState[SELECTED_PLAYER] = "0";
                    PlayerOfferID = 0;
                    BindStatus();
                    if (Request.QueryString[CID] != "" && Request.QueryString[CID] != null)
                    {
                        CampaignID = Convert.ToInt64(Request.QueryString[CID]);

                    }
                    if (Request.QueryString[SID] != "" && Request.QueryString[SID] != null)
                    {
                        SegmentID = Convert.ToInt64(Request.QueryString[SID]);
                        hdnSegmentID.Value = Convert.ToString(SegmentID);
                        objPlyers.SegmentID = SegmentID;
                        LoadSegmentPlayerSearchData(objPlyers);
                    }
                    GetBreadCrumb(CampaignID, SegmentID);
                }
                SETADDBUTTONBYPERMISSION();
            }

        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #endregion

        #region Page Events

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageSegment.aspx?cid=" + Request.QueryString[CID], true);
        }

        protected void LinkbtnClearFilters_Click(object sender, EventArgs e)
        {
            ResetAllFilters();
            rblistPlayerIDs.ClearSelection();
            txtPlayerIDOfferBarCode.Enabled = false;
            ViewState[SELECTED_PLAYER] = "0";
            ddlAssociatedOffers.Enabled = false;
            lnkPlayerSearch.Enabled = false;
            txtPlayer.Enabled = false;
            if (Request.QueryString[SID] != "" && Request.QueryString[SID] != null)
            {
                SegmentID = Convert.ToInt64(Request.QueryString[SID]);
                objPlyers.SegmentID = SegmentID;
                LoadSegmentPlayerSearchData(objPlyers);
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkPlayerSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkPlayerSearch_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState[SELECTED_PLAYER] = "0";
                PlayerManager objPlayer = new PlayerManager();
                PlayerDAL ObjPlayerInfo = new PlayerDAL();
                DataSet lstPlayerInfo = new DataSet();
                DateTime dt = DateTime.MinValue;
                string playerID = txtPlayer.Text.Trim();
                if (playerID.Contains("'"))
                    playerID = Regex.Replace(playerID, @"(')", "''");
                if (playerID.Contains(","))
                    playerID = Regex.Replace(playerID, @"(,)", "€");
                if (playerID.Contains("'"))
                    playerID = Regex.Replace(playerID, @"(')", "''");
                if (playerID.Contains(","))
                    playerID = Regex.Replace(playerID, @"(,)", "€");
                if (txtPlayer.Text != "" && txtPlayer.Text != "Player Id")
                {
                    GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
                    long Ln_Flag = objPlayer.PlayerExists(Convert.ToString(txtPlayer.Text.Trim()),
                        objGroupPermission.VIEWDISCREET);
                    if (Ln_Flag > 0)
                    {
                        lstPlayerInfo = manager.getPlayerInfo(txtPlayer.Text.Trim());
                        if (lstPlayerInfo != null && lstPlayerInfo.Tables.Count > 0 && lstPlayerInfo.Tables[0].Rows.Count > 0)
                        {
                            PlayerManager _playerManager = new PlayerManager();
                            long propertyId = Session[DEFAULT_PROP] != null ? Convert.ToInt64(Session[DEFAULT_PROP]) : 0;
                            long playerId = Convert.ToInt64(lstPlayerInfo.Tables[0].Rows[0]["PlayerID"]);
                            bool merged = Convert.ToBoolean(lstPlayerInfo.Tables[0].Rows[0]["IsMergedPayer"]);
                            bool deceased = _playerManager.PlayerDeceased(playerId);
                            bool temporaryPlayer = _playerManager.IsTempPlayer(playerId);
                            PlayerRestriction playerRestriction = PlayerRestriction(playerId, propertyId, Restrictions.IssueOffer, _objGroupPermission.DAPOVERRIDE);
                            if (playerRestriction.IsRestricted || deceased || merged || temporaryPlayer)
                            {
                                ShowInactivePlayerModal(playerRestriction, merged, deceased || temporaryPlayer, GlobalConstants.MANAGE_SEGMENT_HEADER);
                                return;
                            }

                            if (Request.QueryString[SID] != "" && Request.QueryString[SID] != null)
                            {
                                SegmentID = Convert.ToInt64(Request.QueryString[SID]);
                                objPlyers.SegmentID = Convert.ToInt64(Request.QueryString[CID]);
                                objPlyers.PlayerId = txtPlayer.Text.Trim();
                                DataSet objSegmentPlayerOffers = manager.GetPlayerOfferByCampaignID(objPlyers);
                                if (objSegmentPlayerOffers != null && objSegmentPlayerOffers.Tables[0].Rows.Count > 0)
                                {
                                    var segmentName = string.Empty;
                                    Segment objSegment = new Segment();
                                    objSegment.SegmentID = SegmentID;
                                    segmentName = Convert.ToString(objSegmentPlayerOffers.Tables[0].Rows[0]["SegmentName"]);
                                    var msg = $"Player {txtPlayer.Text.Trim()} already exists in segment {segmentName}";
                                    ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, "SuccessMessage('','" + msg + "');", true);
                                    return;
                                }
                            }
                            txtFirstName.Text = lstPlayerInfo.Tables[0].Rows[0]["FirstName"].ToString();
                            txtLastName.Text = lstPlayerInfo.Tables[0].Rows[0]["LastName"].ToString();
                            hidPlayerID.Value = lstPlayerInfo.Tables[0].Rows[0]["PlayerID"].ToString();
                        }
                    }
                    else
                    {
                        lblPlayerErrorMsg.Text = GlobalConstants.PlayerNotFound;
                        txtFirstName.Text = string.Empty;
                        txtLastName.Text = string.Empty;
                    }
                }
                else
                {
                    lblPlayerErrorMsg.Text = "Please Enter PlayerID.";
                    txtFirstName.Text = string.Empty;
                    txtLastName.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkPlayerSearch_Click", "ManageSegmentPlayers", ex.Message);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (PlayerOfferID == 0 && ViewState[SELECTED_PLAYER].ToString() == "0")
                {
                    if (ValidationForPlayer(null))
                    {
                        long PlayerMode = 0;
                        long _lnPropId = 0;
                        long PlayerID = 0;
                        if (Request.QueryString[SID] != "" && Request.QueryString[SID] != null)
                        {
                            SegmentID = Convert.ToInt64(Request.QueryString[SID]);
                        }

                        if (hidPlayerID.Value != "")
                        {
                            PlayerID = Convert.ToInt64(hidPlayerID.Value);
                        }
                        ConfigInfo objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
                        if (objInfo != null)
                        {
                            PlayerMode = (int)PlayerID % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                        }
                        long ret = 0;
                        _lnPropId = Convert.ToInt64(Session[DEFAULT_PROP]);
                        // Call web api for 

                        ret = manager.AssignOfferToPlayer(PlayerID, SegmentID, PlayerMode, _lnPropId, null, DateTime.Now,
                            DateTime.Now, objSessionInfo.LoginName, txtPlayerIDOfferBarCode.Text.Trim(), objSessionInfo.LoginName);
                        if (ret > 0)
                        {
                            ResetAll();
                            rblistPlayerIDs.ClearSelection();
                            ResetAllFilters();
                            if (Request.QueryString[SID] != "" && Request.QueryString[SID] != null)
                            {
                                SegmentID = Convert.ToInt64(Request.QueryString[SID]);
                                objPlyers.SegmentID = SegmentID;
                                LoadSegmentPlayerSearchData(objPlyers);
                            }
                            ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE,
                                "SuccessMessage('','The offers have been assigned successfully.');", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE,
                                "SuccessMessage('warn','Error Occurred while assigning offers to Patron.');", true);
                        }
                    }
                }
                else if (ViewState[SELECTED_PLAYER].ToString() == "1" && PlayerOfferID > 0)
                {
                    if (ValidationForPlayer(PlayerOfferID))
                    {
                        PlyersOffer objplPlyersOffer = new PlyersOffer();
                        objplPlyersOffer.PlayerOfferID = PlayerOfferID;
                        objplPlyersOffer.PlayerOfferBarCodeValue = txtPlayerIDOfferBarCode.Text.Trim();
                        long result = manager.UpdateOfferPlayerDetail(objplPlyersOffer);
                        if (result > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE,
                                "SuccessMessage('','The changes have been successfully saved.');", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, "SuccessMessage('warn','Unable to save offer.');", true);
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, "SuccessMessage('warn','Please select offer first.');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageSegmentPlayers", ex.Message);
                ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE,
                    "SuccessMessage('warn','The changes haven't been saved.');", true);
            }

        }

        protected void linkbtnSearch_Click(object sender, EventArgs e)
        {
            PlyersOffer objPlyers = new PlyersOffer();
            objPlyers.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
            objPlyers.PlayerId = txtPlayerIDFilter.Text.Trim();
            objPlyers.IsActive = hdnStatus.Value.TrimEnd(',') == string.Empty ? null : hdnStatus.Value.TrimEnd(',');
            LoadSegmentPlayerSearchData(objPlyers);
            txtPlayerIDOfferBarCode.Enabled = false;
            ViewState[SELECTED_PLAYER] = "0";

            ddlAssociatedOffers.Enabled = false;
            lnkPlayerSearch.Enabled = false;
            txtPlayer.Enabled = false;
        }

        protected void rblistPlayerIDs_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string UniversalPlayerID = string.Empty;
                UniversalPlayerID = rblistPlayerIDs.SelectedItem.Text.Trim();
                if (UniversalPlayerID != "")
                {
                    ResetAll();
                    SegmentID = Convert.ToInt64(Request.QueryString[SID]);
                    hdnSegmentID.Value = Convert.ToString(SegmentID);
                    objPlyers.SegmentID = SegmentID;
                    objPlyers.PlayerId = UniversalPlayerID;
                    objPlyers.IsActive = hdnStatus.Value.TrimEnd(',') == string.Empty ? null : hdnStatus.Value.TrimEnd(',');
                    DataSet dsPlayerdetails = manager.GetPlyersBySegment(objPlyers);
                    txtPlayer.Enabled = false;
                    lnkPlayerSearch.Enabled = false;
                    txtPlayerIDOfferBarCode.Enabled = false;
                    ddlAssociatedOffers.Enabled = true;
                    // DataSet dsPlayerdetails = manager.GetPlayerOfferByID(PlayerOfferID);
                    if (dsPlayerdetails != null && dsPlayerdetails.Tables.Count > 0)
                    {
                        if (dsPlayerdetails.Tables[0].Rows.Count > 0)
                        {
                            DataSet objSegmentPlayerOffers = manager.GetPlayerOfferBySegmentID(objPlyers);
                            BindAllPlayers(objSegmentPlayerOffers);                           
                            txtPlayer.Text = Convert.ToString(dsPlayerdetails.Tables[0].Rows[0][UNI_PLAYER_ID]);
                            Session["UniversalSearchPlayerID"] = Convert.ToString(dsPlayerdetails.Tables[0].Rows[0][UNI_PLAYER_ID]);
                            hidPlayerID.Value = Convert.ToString(dsPlayerdetails.Tables[0].Rows[0][UNI_PLAYER_ID]);
                            txtFirstName.Text = Convert.ToString(dsPlayerdetails.Tables[0].Rows[0]["PlayerFName"]);
                            txtLastName.Text = Convert.ToString(dsPlayerdetails.Tables[0].Rows[0]["PlayerLName"]);
                        }
                    }

                    ViewState[SELECTED_PLAYER] = "1";
                    PlayerOfferID = 0;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ResetAll", "ManageSegmentPlayers", ex.Message);

            }

        }

        protected void lnkAddNewPlayers_Click(object sender, EventArgs e)
        {
            ResetAll();
            rblistPlayerIDs.ClearSelection();
            ResetAllFilters();
            if (Request.QueryString[SID] != "" && Request.QueryString[SID] != null)
            {
                SegmentID = Convert.ToInt64(Request.QueryString[SID]);
                objPlyers.SegmentID = SegmentID;
                LoadSegmentPlayerSearchData(objPlyers);
            }

            txtPlayer.Focus();
            txtPlayer.Enabled = true;
            lnkPlayerSearch.Enabled = true;
            txtPlayerIDOfferBarCode.Enabled = false;
            ddlAssociatedOffers.Enabled = false;
            PlayerOfferID = 0;
        }

        protected void wddStatus_SelectionChanged(object sender, DropDownSelectionChangedEventArgs e)
        {
            if (e.NewSelection is DropDownItem[])
            {
                var items = e.NewSelection as DropDownItem[];
                _status = string.Join(", ", items.Select(i => i.Value));

            }
        }

        #endregion

        #region Methods

        public void ResetAll()
        {
            try
            {
                ViewState[SELECTED_PLAYER] = "0";
                txtPlayer.Text = string.Empty;
                txtPlayerID.Text = string.Empty;
                txtPlayerIDOfferBarCode.Text = string.Empty;
                // ddlAssociatedOffers.SelectedValue="-1";
                txtFirstName.Text = string.Empty;
                txtLastName.Text = string.Empty;
                txtStatus.Text = string.Empty;
                txtPlayerOfferName.Text = string.Empty;
                hidPlayerID.Value = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ResetAll", "ManageSegmentPlayers", ex.Message);

            }
        }

        public void ResetAllFilters()
        {
            txtPlayerIDFilter.Text = string.Empty;
            ClearStatus();
        }

        private void BindOffers(DataSet objOffers)
        {
            try
            {
                if (objOffers != null && objOffers.Tables[0].Rows.Count > 0)
                {
                    ddlAssociatedOffers.DataSource = objOffers;
                    ddlAssociatedOffers.DataTextField = OFFER_NAME;
                    ddlAssociatedOffers.DataValueField = PLAYER_OFFER_ID;
                    ddlAssociatedOffers.DataBind();
                    var li = new ListItem { Text = "Select", Value = "-1" };
                    ddlAssociatedOffers.Items.Insert(0, li);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadSegmentPlayerSearchData", "ManageSegmentPlayers", ex.Message);

            }
        }

        private void BindAllPlayers(DataSet objOffers)
        {
            try
            {
                if (objOffers != null && objOffers.Tables[0].Rows.Count > 0)
                {
                    ddlAssociatedOffers.Items.Clear();
                    ddlAssociatedOffers.ClearSelection();
                    ddlAssociatedOffers.DataSource = objOffers;
                    ddlAssociatedOffers.DataTextField = OFFER_NAME;
                    ddlAssociatedOffers.DataValueField = PLAYER_OFFER_ID;
                    ddlAssociatedOffers.DataBind();
                    var li = new ListItem { Text = "Select", Value = "-1" };
                    ddlAssociatedOffers.Items.Insert(0, li);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadSegmentPlayerSearchData", "ManageSegmentPlayers", ex.Message);

            }
        }

        private void LoadSegmentPlayerSearchData(PlyersOffer objPlyers)
        {
            try
            {
                DataSet objSegmentPlayer = manager.GetPlyersBySegment(objPlyers);
                DataSet objSegmentPlayerOffers = manager.GetPlayerOfferBySegmentID(objPlyers);
                BindAllPlayers(objSegmentPlayerOffers);
                rblistPlayerIDs.Items.Clear();
                //foreach (DataRow row in objSegmentPlayer.Tables[0].Rows)
                //{
                //    ListItem lstItem = new ListItem();
                //    lstItem.Text = Convert.ToString(row["UniversalPlayerID"]);
                //    lstItem.Value = Convert.ToString(row["PlayerOfferID"]);
                //    lstItem.Attributes.Add("title", Convert.ToString(row[OFFER_NAME]));
                //    rblistPlayerIDs.Items.Add(lstItem);
                //}
                if (objSegmentPlayer != null && objSegmentPlayer.Tables[0].Rows.Count > 0)
                {
                    rblistPlayerIDs.DataSource = objSegmentPlayer;
                    rblistPlayerIDs.DataValueField = "PlayerID";
                    rblistPlayerIDs.DataTextField = UNI_PLAYER_ID;
                    rblistPlayerIDs.DataBind();
                }

                ResetAll();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadSegmentPlayerSearchData", "ManageSegmentPlayers", ex.Message);

            }

        }

        private void BindStatus()
        {
            DataTable dtStatus = new DataTable();
            dtStatus.Columns.Add(new DataColumn("Name", typeof(String)));
            dtStatus.Columns.Add(new DataColumn("ID", typeof(String)));

            dtStatus.Rows.Add(new string[] { "Active", "1" });
            dtStatus.Rows.Add(new string[] { "Redeemed", "2" });
            dtStatus.Rows.Add(new string[] { "Voided", "3" });
            dtStatus.Rows.Add(new string[] { "Deleted", "4" });
            dtStatus.Rows.Add(new string[] { "Expired", "5" });

            wddStatus.DataSource = dtStatus;
            wddStatus.TextField = "Name";
            wddStatus.ValueField = "ID";
            wddStatus.DataBind();
            ClearStatus();
        }


        private bool ValidationForPlayer(long? playerOfferID)
        {
            if (hidPlayerID.Value == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE,
                              "SuccessMessage('warn','Click on the search icon to validate the player');", true);
                return false;
            }

            if (txtPlayerIDOfferBarCode.Text.Trim() != "")
            {

                if (manager.IsBarcodeExists(txtPlayerIDOfferBarCode.Text.Trim(), playerOfferID))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE,
                                  "SuccessMessage('warn','Barcode has already been assigned.');", true);

                    return false;
                }
            }

            return true;
        }

        public void ClearStatus()
        {
            wddStatus.ClearSelection();
            wddStatus.SelectedItemIndex = 0;
            wddStatus.SelectedItems.Clear();
            wddStatus.CurrentValue = "Active";
        }

        public void GetBreadCrumb(long CampaignID, long SegmentID)
        {
            var campaignName = string.Empty;
            var segmentName = string.Empty;
            var campaignDetail = manager.GetCampaignDetails(CampaignID);

            Segment objSegment = new Segment();
            objSegment.SegmentID = SegmentID;
            if (Session[DEFAULT_PROP] != null && !string.IsNullOrEmpty(Session[DEFAULT_PROP].ToString()))
            {
                objSegment.PropertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
            }
            var segmentDetail = manager.GetSegmentBySegmentID(objSegment);

            if (campaignDetail != null && campaignDetail.Tables.Count > 0)
                campaignName = Convert.ToString(campaignDetail.Tables[0].Rows[0]["CampaignName"]);

            if (segmentDetail != null && segmentDetail.Tables.Count > 0)
                segmentName = Convert.ToString(segmentDetail.Tables[0].Rows[0]["SegmentName"]);

            dvBCPlayers.InnerHtml =
                string.Format("<span><a class='breadcrumb' href='ManageCampaignEdit.aspx?Campid={0}&mode=View'>{1}</a></span>" +
                              "<span>  >>  </span><span><a class='breadcrumb' href='ManageSegment.aspx?cid={0}&sid={2}'>{3}</a></span><span>  >>  Manage Segment Players<span>"
                    , CampaignID.ToString(), campaignName, SegmentID.ToString(), segmentName);
        }

        #endregion
        public void ResetAllOffers()
        {
            txtPlayerIDOfferBarCode.Text = string.Empty;
            txtStatus.Text = string.Empty;
            txtPlayerOfferName.Text = string.Empty;
            txtPlayerID.Text = string.Empty;
        }
        protected void ddlAssociatedOffers_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ResetAllOffers();
                long OfferId = Convert.ToInt64(ddlAssociatedOffers.SelectedValue);
                if (OfferId > 0)
                {
                    txtPlayer.Enabled = false;
                    lnkPlayerSearch.Enabled = false;
                    txtPlayerIDOfferBarCode.Enabled = true;
                    DataSet dsPlayerdetails = manager.GetPlayerOfferByID(OfferId);
                    if (dsPlayerdetails != null && dsPlayerdetails.Tables.Count > 0)
                    {
                        if (dsPlayerdetails.Tables[0].Rows.Count > 0)
                        {
                            PlayerOfferID = Convert.ToInt64(ddlAssociatedOffers.SelectedValue);
                            txtPlayerID.Text = Convert.ToString(dsPlayerdetails.Tables[0].Rows[0]["PlayerOfferID"]);
                            txtPlayerIDOfferBarCode.Text = Convert.ToString(dsPlayerdetails.Tables[0].Rows[0]["Barcode"]);
                            txtStatus.Text = Convert.ToString(dsPlayerdetails.Tables[0].Rows[0]["Status"]);
                            txtPlayerOfferName.Text = Convert.ToString(dsPlayerdetails.Tables[0].Rows[0][OFFER_NAME]);

                            if (txtPlayerOfferName.Text.Length >= 17)
                            {
                                txtPlayerOfferName.Height = 63;
                            }
                            else
                            {
                                txtPlayerOfferName.Height = 32;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlAssociatedOffers_SelectedIndexChanged", "ManageSegmentPlayers", ex.Message);

            }
        }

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
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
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
                message = GlobalConstants.FUNCTIONNOTALLOWED;
            }
            else if (playerRestriction.IsRestricted)
            {
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
            }
            message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            ucMessage.ShowCloseButton = false;
            ucMessage.ShowProceedButton = true;
            ucMessage.HeaderText = Localize("ManageSegments");
            ucMessage.BodyText = message;
            ucMessage.ProceedButtonText = Globalize("Close");            
            ucMessage.ModalType = Enums.ModalType.Warning;
            ucMessage.ShowMessageBox_AsyncPostback();
            return;
        }

        private void SETADDBUTTONBYPERMISSION()
		{
            List<OfferDetails> list = manager.GetMasterOffersListBySegmentID(SegmentID);
            bool isPrivateSegment = list.Any(x => x.IsPrivate.Value);
            if (isPrivateSegment && !_objGroupPermission.SEARCHADDPLAYERPRIVATEOFFER)
			{
                lnkAddNewPlayers.Enabled = false;
                btnSave.Enabled = false;
            }               

        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerEventBlock : BasePage
    {
        #region Private Variables
        readonly EventBlockManager _objEventBlock = new EventBlockManager();
        SessionInfo _objSessionInfo = new SessionInfo();
        long _playerId;
        bool _deceased, _tempPlayer, archived;
        GroupPermissionInfo _objGroupPermission;
        IExclusionManager _exclusionManager;
        long _propertyId = 0;

        private List<EventBlocks> EventBlockViewState
        {
            get
            {
                return (ViewState["lstEvntBlck"] != null)
                    ? (List<EventBlocks>)ViewState["lstEvntBlck"]
                    : null;
            }
            set { ViewState["lstEvntBlck"] = value; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is merge victim.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is merge victim; otherwise, <c>false</c>.
        /// </value>
        private bool _IsMergeVictim
        {
            get
            {
                if (Session[ISMERGEVICTIM] != null)
                {
                    return (bool)Session[ISMERGEVICTIM];
                }
                else
                {
                    _playerId = Convert.ToInt64(Session[PLAYERID].ToString());

                    MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                    bool result = _IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(_playerId);
                    return result;
                }
            }
            set
            {
                Session[ISMERGEVICTIM] = value;
            }
        }
        #endregion

        #region Constants
        private const string DEFAULT_PROP = "DefaultProp";
        private const string ISMERGEVICTIM = "IsMergeVictim";
        private const string PLAYERID = "PlayerId";
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (Session[DEFAULT_PROP] != null)
            {
                _propertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
            }
            if (Session[PLAYERID] != null)
            {
                _playerId = Convert.ToInt64(Session[PLAYERID].ToString());
                if (Session[PLAYERID] != null)
                {
                    _playerId = Convert.ToInt32(Session[PLAYERID]);
                }

                if (_playerId != 0)
                {
                    var objPlayerManager = new PlayerManager();
                    _deceased = objPlayerManager.PlayerDeceased(_playerId);
                    _tempPlayer = objPlayerManager.IsTempPlayer(_playerId);
                    Session["Tag_ViewBlock"] = "";

                    PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
                    DataTable dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(_playerId);
                    if ((dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
                    {
                        archived = String.IsNullOrEmpty(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString()) ? false : Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString());
                    }
                }
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (this.ValidatePageOnInitialization("EBM_EVENTBLOCKVIEW", "EVENT BLOCK", ref _objSessionInfo, ref _objGroupPermission, CommonPopup))
                {
                    if (!IsPostBack)
                    {
                        string groupList = string.Empty;
                        if (Session["ADGroupList"] != null)
                        {
                            groupList = Convert.ToString(Session["ADGroupList"]);
                        }
                        var objGroupPermissionManager = new GroupPermissionManager();
                        GroupPermissionInfo objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(groupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                        btnAdd.Visible = objGroupPermissionInfo.EBM_EVENTBLOCKEDIT;
                        if (objGroupPermissionInfo.EBM_EVENTBLOCKEDIT)
                        {
                            btnAdd.Visible = true; btnAdd.RemoveCssClass("InactiveCommandButton");
                            btnAdd.AddCssClass("CommandButton");
                            btnAdd.Enabled = true;
                        }
                        else
                        {
                            btnAdd.RemoveCssClass("CommandButton");
                            btnAdd.AddCssClass("InactiveCommandButton");
                            btnAdd.Enabled = false;
                        }
                        BindGrid(_playerId);
                        DisplayPlayerInfo();
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
                    }
                }

            }
            else
            {
                Response.Redirect("Home.aspx", true);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #endregion

        #region Control Events
        /// <summary>
        /// Handles the Click event of the btnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            PlayerRestriction playerRestriction = PlayerRestriction(_playerId, _propertyId, Restrictions.IssueEventBlockManagementReservations, _objGroupPermission.DAPOVERRIDE);
            if (!playerRestriction.IsRestricted && !_deceased && !_tempPlayer && !_IsMergeVictim && !archived)
            {
                BindGridSchedules(_playerId);
                pnlAdd.Visible = true;
                pnlView.Visible = false;
            }
            else
            {
                ShowInactivePlayerModal(playerRestriction, _IsMergeVictim, _deceased || _tempPlayer, archived, GlobalConstants.EVENT_BLOCK_HEADER);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnView_Click(object sender, EventArgs e)
        {
            PlayerRestriction playerRestriction = PlayerRestriction(_playerId, _propertyId, Restrictions.RsvpEventBlockManagementReservations, _objGroupPermission.DAPOVERRIDE);
            if (!(playerRestriction.IsRestricted && playerRestriction.ExclusionPlan.ExclusionPlanName.IsIn("DAP", "Self-Exclusion")) && !_deceased && !_tempPlayer && !_IsMergeVictim && !archived)
            {
                if (eventBlockGrid.Behaviors.Selection.SelectedRows.Count > 0)
                {
                    GridRecord one = eventBlockGrid.Behaviors.Selection.SelectedRows[0];
                    var onekey = one.DataKey;

                    long blockAllocationId = Convert.ToInt64(one.Items[7].Text);
                    //Session["BucketIdOfBucketView"] = EventBlockViewState.FirstOrDefault(x => x.BlockAllocationID.Equals(blockAllocationId))?.BucketID;
                    Session["BucketViewIdForCharge"] = EventBlockViewState.FirstOrDefault(x => x.BlockAllocationID.Equals(blockAllocationId))?.BucketViewID;
                    Session["PropertyIdBasedOnEvent"] = EventBlockViewState.FirstOrDefault(x => x.BlockAllocationID.Equals(blockAllocationId))?.PropertyId;

                    Session["EventId_View"] = one.Items[6].Text;
                    Session["BlocationId"] = onekey[0];
                    Session["EventState"] = "view";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchActicveEventSchedule", "LaunchActicveEventSchedule();", true);
                }
            }
            else
            {
                ShowInactivePlayerModal(playerRestriction, _IsMergeVictim, _deceased || _tempPlayer, archived, GlobalConstants.EVENT_BLOCK_HEADER);
            }
        }

        protected void btnPopupClose_OnClick(object sender, EventArgs e)
        {
            wdwPopupWarning.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void ChkStatusChanged(object sender, EventArgs e)
        {
            BindGrid(_playerId);
        }

        protected void btnEventDetails_Click(object sender, EventArgs e)
        {
            if ((Session["EventId_View"].ToString() != "")
                && Session["PlayerNameUniversal"] != null)
            {
                Session["EventState"] = "add";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchActicveEventSchedule", $"LaunchActicveEventSchedule('{Session["PlayerNameUniversal"]}');", true);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlAdd.Visible = false;
            pnlView.Visible = true;
        }
        #endregion

        #region Custom Methods
        private void BindGrid(long playerId)
        {
            try
            {
                var lstBlocks = EventBlockViewState = _objEventBlock.GetEventBlocks(playerId, ConcatenateCheckBoxItems());
                Session["PlayerId"] = playerId;
                eventBlockGrid.DataSource = lstBlocks;
                eventBlockGrid.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", "PlayerEventBlock", ex.Message);
            }
        }

        private void BindGridSchedules(long playerId)
        {
            try
            {
                var lstEventSchedules = _objEventBlock.GetEventSchedule(playerId, Convert.ToString(_objSessionInfo.ADGroups));
                if (lstEventSchedules.Count > 0)
                {
                    grdActiveEventSchedules.DataSource = lstEventSchedules;
                    grdActiveEventSchedules.DataBind();
                }
                else
                {
                    grdActiveEventSchedules.DataSource = null;
                    grdActiveEventSchedules.DataBind();
                }
                btnEventDetails.RemoveCssClass("CommandButton");
                btnEventDetails.AddCssClass("InactiveCommandButton");
                btnEventDetails.Enabled = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", "PlayerEventBlock", ex.Message);
            }
        }

        private string ConcatenateCheckBoxItems()
        {
            string statusList = (bool)chkInvited.Checked ? "6" : "";
            statusList = (bool)chkRsvp.Checked ? statusList + ",1" : statusList;
            statusList = (bool)chkWaitlist.Checked ? statusList + ",5" : statusList;
            statusList = (bool)chkPickedUp.Checked ? statusList + ",2" : statusList;
            statusList = (bool)chkNoShow.Checked ? statusList + ",3" : statusList;
            statusList = (bool)chkCancelled.Checked ? statusList + ",4" : statusList;
            statusList = (bool)chkAccepted.Checked ? statusList + ",7" : statusList;
            statusList = (bool)chkDeclined.Checked ? statusList + ",8" : statusList;
            if (statusList.Length > 0 && statusList.Substring(0, 1) == ",")
                statusList = statusList.Substring(1, statusList.Length - 1);
            return statusList;
        }
        private void DisplayPlayerInfo()
        {
            string strUniversalPlayerId = Convert.ToString(Session["str_UniversalPlayerID"]);
            lblUniversalID.Text = strUniversalPlayerId;
            List<PlayerInfo> lstPlayerInfo = PlayerDAL.getPlayerInfo(strUniversalPlayerId.Trim());
            lblPatronName.Text = lstPlayerInfo.Count > 0 ? Convert.ToString(lstPlayerInfo[0].MIDDLENAME) : "";
        }

        #endregion

        #region Grid Events
        protected void eventBlockGrid_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            GridRecord selectedRow = e.CurrentSelectedRows[0];

            if (selectedRow != null)
            {
                btnView.Enabled = true;
                btnView.RemoveCssClass("InactiveCommandButton");
                btnView.AddCssClass("CommandButton");
            }
            else
            {
                btnView.Enabled = false;
                btnView.RemoveCssClass("CommandButton");
                btnView.AddCssClass("InactiveCommandButton");
            }
        }

        protected void eventBlockGrid_DataFiltering(object sender, FilteringEventArgs e)
        {
            BindGrid(_playerId);
        }

        protected void grdActiveEventSchedules_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            try
            {
                var data = new List<EventSchedules>();

                GridRecord selectedRow = null;

                if (e.CurrentSelectedRows.Count > 0)
                {
                    selectedRow = e.CurrentSelectedRows[0];
                }


                Session["EventScheduleData"] = selectedRow;
                long eventid = 0;
                if (selectedRow != null && selectedRow.Items[7] != null)
                {
                    eventid = Convert.ToInt64(selectedRow.Items[7].Text);
                }
                if (eventid > 0)
                {
                    List<EventSchedules> lstEventSchedules = _objEventBlock.GetEventSchedule(_playerId, Convert.ToString(_objSessionInfo.ADGroups));
                    if (lstEventSchedules.Count > 0)
                        data = lstEventSchedules.Where(a => selectedRow != null && (a.EventScheduleId == Convert.ToInt64(selectedRow.Items[7].Text) && (a.Transactions != null && a.Transactions.Count > 0))).ToList();
                    if (data.Count > 0)
                    {
                        if (selectedRow != null)
                        {
                            hdnScheduleID.Value = Convert.ToString(selectedRow.Items[7].Text);
                            Session["EventId_View"] = Convert.ToString(selectedRow.Items[7].Text);
                        }
                        btnEventDetails.Enabled = true;
                        btnEventDetails.RemoveCssClass("InactiveCommandButton");
                        btnEventDetails.AddCssClass("CommandButton");
                    }
                    else
                    {
                        Session["EventId_View"] = null;
                        btnEventDetails.Enabled = false;
                        btnEventDetails.RemoveCssClass("CommandButton");
                        btnEventDetails.AddCssClass("InactiveCommandButton");
                    }
                }
                else
                {
                    Session["EventId_View"] = null;
                    btnEventDetails.Enabled = false;
                    btnEventDetails.RemoveCssClass("CommandButton");
                    btnEventDetails.AddCssClass("InactiveCommandButton");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", "grdActiveEventSchedules_RowSelectionChanged", ex.Message);
            }
        }

        protected void grdActiveEventSchedules_OnPageIndexChanged(object sender, PagingEventArgs e)
        {
            BindGridSchedules(_playerId);
        }
        protected void eventBlockGrid_OnPageIndexChanged(object sender, PagingEventArgs e)
        {
            BindGrid(_playerId);
        }

        protected void grdActiveEventSchedules_DataFiltering(object sender, FilteringEventArgs e)
        {
            BindGridSchedules(_playerId);
        }
        #endregion

        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        private void ShowInactivePlayerModal(PlayerRestriction playerRestriction, bool merged, bool deceased, bool archived, string header)
        {
            string message = string.Empty;
            if (merged || deceased || archived)
            {
                message = GlobalConstants.FUNCTIONNOTALLOWED;
            }
            else if (playerRestriction.IsRestricted)
            {
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
            }
            message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
        }
    }
}
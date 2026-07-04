using Ati.Buckets.Models.Messages;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class DashboardPlayerGroups : BasePage
    {
        #region Variables, Properties & Objects
        IExclusionManager _exclusionManager;
        private readonly GroupManager _objManager = new GroupManager();
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;
        private const string GroupBenefits = "tx.groupbenefits";
        long playerId = 0;
        private DateTime GridSelectedDateTime
        {
            get => (DateTime)ViewState["GridSelectedDateTime"];
            set => ViewState["GridSelectedDateTime"] = value;
        }
        #endregion Variables, Properties & Objects

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("VIEWPLAYERGROUPSTAB", "GROUPS", ref _objSessionInfo, ref _objGroupPermission, CommonPopup))
            {
                #region Permissions
                if (Session[GlobalConstants.GROUP_PERMISSION] != null)
                    _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];

                if (Session[GlobalConstants.USERSESSIONDATA] != null)
                    _objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];

                if (_objGroupPermission != null && !_objGroupPermission.VIEWPLAYERGROUPSTAB)
                {
                    const string msg = "User does not have permissions to use this function";
                    ScriptManager.RegisterStartupScript(Page, GetType(), "Groups Disclaimers", "PumaMessage('" + msg + "', 'Groups');", true);
                    return;
                }
                btnAddActiveGroup.Visible = _objGroupPermission?.ADDPLAYERTOGROUP ?? false;
                #endregion

                if (Session[GlobalConstants.PLAYERID] != null)
                {
                    playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                    if (!IsPostBack)
                    {
                        BindPlayerAssociatedGroups();
                    }
                }
                else
                {
                    Response.Redirect("Home.aspx", true);
                }

            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                btnAddToGroup.Enabled = uc_GroupSearchView.SelectedGroupMasterId > 0;
                upDashboardGroup.Update();
            }
        }

        #region Groups

        /// <summary>
        /// Handles the Click event of the btnAddToGroup control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddToGroup_Click(object sender, EventArgs e)
        {
            PlayerValid playerValidStatus = PlayerInactiveStatus();
            if (!string.IsNullOrEmpty(playerValidStatus.ErrorMessage))
            {
                ShowInactivePlayerModal(playerValidStatus.ErrorMessage);
            }
            else
            {
                DateTimeOffset currentPropertyDateTimeOffset = WebAppPageHelper.GetPropertyDateTimeOffset(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]));
                string errorMessage;
                var patron = new Patron()
                {
                    GroupMasterID = uc_GroupSearchView.SelectedGroupMasterId,
                    UniversalPlayerID = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]),
                    AddedDTO = currentPropertyDateTimeOffset,
                    IsDapOverrideGranted = _objGroupPermission.DAPOVERRIDE
                };
                var patrons = new List<Patron>() { patron };
                bool result = ApiHelper.RestApiAccess.AddPlayersToGroup(uc_GroupSearchView.SelectedGroupMasterId, patrons, out errorMessage);
                if (uc_GroupSearchView.SelectedStartDate != DateTime.MinValue && uc_GroupSearchView.SelectedStartDate <= currentPropertyDateTimeOffset.Date)
                {
                    LoggingManager.WriteInfo("Starting process for for sending request for assigning group benefits to player");
                    GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
                    benefitsAssignmentRequest.PlayerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                    benefitsAssignmentRequest.PropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
                    benefitsAssignmentRequest.CurrentDate = currentPropertyDateTimeOffset.Date;
                    benefitsAssignmentRequest.UserID = (int)ApiHelper.SessionUserId;
                    benefitsAssignmentRequest.GroupMasterID = uc_GroupSearchView.SelectedGroupMasterId;
                    benefitsAssignmentRequest.RemoveGroupBenefits = false;
                    ApiHelper.RestApiAccess.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);
                    LoggingManager.WriteInfo("Finished process for sending request for assigning group benefits to player");
                }
                ShowActionMessage(isAdd: true, result: result, message: errorMessage);
                ShowActiveGroups();
                upDashboardGroup.Update();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancelAndReturn control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelAndReturn_Click(object sender, EventArgs e)
        {
            lblAddErrorMessage.Text = String.Empty;
            uc_GroupSearchView.SelectedGroupMasterId = 0;
            BindPlayerAssociatedGroups();
        }

        protected void grid_GroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;
                uc_GroupSearchView.SelectedGroupMasterId = Convert.ToInt32(row.Cells[1].Text);
                if (row.RowIndex == rowIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    row.ToolTip = string.Empty;
                }
                else
                {
                    row.BackColor = ColorTranslator.FromHtml("#ffffff");
                }
                btnAddToGroup.Visible = _objGroupPermission?.ADDPLAYERTOGROUP ?? false;
                lblAddErrorMessage.Text = String.Empty;
                upDashboardGroup.Update();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occurred while selecting row in Groups' grid : {ex}");
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAddActiveGroup_Click(object sender, EventArgs e)
        {
            PlayerValid playerValidStatus = PlayerInactiveStatus();
            if (!string.IsNullOrEmpty(playerValidStatus.ErrorMessage))
            {
                ShowInactivePlayerModal(playerValidStatus.ErrorMessage);
            }
            else
            {
                pnlGroups.Visible = true;
                pnlPlayerGroup.Visible = false;
                ShowActiveGroups();
            }
        }

        private void ShowActiveGroups()
        {
            List<GroupModel> lstPlayersActiveGroups = GetUIPlayerGroups(isActive: true);
            uc_GroupSearchView.ResetGroupSearch();
            uc_GroupSearchView.ResetGridPageIndex();
            uc_GroupSearchView.SkipRecords = lstPlayersActiveGroups.Count;
            uc_GroupSearchView.GroupMasterIds = lstPlayersActiveGroups?.Select(x => x.GroupMasterID).ToList();
            uc_GroupSearchView.btnSearchResult_Click(null, null);
        }
        #endregion Groups

        #region Player's Groups
        enum PlayerGroupRowIndex
        {
            No = 0,
            GroupMasterID = 1,
            GroupName = 2,
            GroupTypeName = 3,
            ContactName = 4,
            StartDate = 5,
            EndDate = 6,
            Status = 7,
            Active = 8,
            GroupBenefitID = 9
        };

        private List<GroupModel> PlayerGroups
        {
            get => (ViewState["PlayerGroups"] != null) ? (List<GroupModel>)ViewState["PlayerGroups"] : new List<GroupModel>();
            set
            {
                ViewState["PlayerGroups"] = value;
            }
        }

        private void BindPlayerAssociatedGroups(bool isResetErrorMessage = true)
        {
            try
            {
                if (isResetErrorMessage)
                {
                    lblRemoveErrorMessage.Text = string.Empty;
                }
                pnlPlayerGroup.Visible = true;
                pnlGroups.Visible = false;
                btnRemovePlayerGroup.Enabled = false;
                btnRemovePlayerGroup.Visible = _objGroupPermission.DELETEPLAYERGROUP;
                grid_PlayerGroupList.ClearDataSource();
                grid_PlayerGroupList.ResetPageIndex();
                BindPlayerGroups(isForceLoad: true);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        protected void grid_PlayerGroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindCustomGrid(DBUtil.ListToDataTable<GroupModel>(PlayerGroups));
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;
                hdnSelectedGroupId.Value = row.Cells[(int)PlayerGroupRowIndex.GroupMasterID].Text;
                GridSelectedDateTime = Convert.ToDateTime(row.Cells[(int)PlayerGroupRowIndex.StartDate].Text);
                if (row.RowIndex == rowIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    row.ToolTip = string.Empty;
                }
                else
                {
                    row.BackColor = ColorTranslator.FromHtml("#ffffff");
                }
                btnRemovePlayerGroup.Visible = btnRemovePlayerGroup.Enabled = chkActive.Checked && _objGroupPermission.DELETEPLAYERGROUP;
                upDashboardGroup.Update();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occurred while selecting row in PlayerGroup's grid : {ex}");
            }
        }

        protected void grid_PlayerGroupList_OnPageIndexChanging(object sender, EventArgs e)
        {
            BindPlayerGroups(isForceLoad: false);
            btnRemovePlayerGroup.Enabled = false;
            btnRemovePlayerGroup.Visible = _objGroupPermission.DELETEPLAYERGROUP;
        }

        private void BindPlayerGroups(bool isForceLoad)
        {
            try
            {
                if (isForceLoad || PlayerGroups?.Count == 0)
                {
                    var playerGroups = this.GetUIPlayerGroups(isActive: chkActive.Checked);
                    if (playerGroups != null)
                    {
                        PlayerGroups = playerGroups;
                    }
                }
                BindCustomGrid(DBUtil.ListToDataTable<GroupModel>(PlayerGroups));
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void BindCustomGrid(DataTable data)
        {
            grid_PlayerGroupList.DataSource = data;
            grid_PlayerGroupList.DataKeyNames = new string[] { "GroupMasterId" };
            grid_PlayerGroupList.DataBind();
        }

        protected void grid_PlayerGroupList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            switch (e.Row.RowType)
            {
                case DataControlRowType.Header:
                    {
                        e.Row.Cells[(int)PlayerGroupRowIndex.No].Visible = false;
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupMasterID].Visible = false;
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].Visible = true;
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].Visible = true;
                        e.Row.Cells[(int)PlayerGroupRowIndex.ContactName].Visible = false;
                        e.Row.Cells[(int)PlayerGroupRowIndex.StartDate].Visible = true;
                        e.Row.Cells[(int)PlayerGroupRowIndex.EndDate].Visible = true;
                        e.Row.Cells[(int)PlayerGroupRowIndex.Status].Visible = true;
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupBenefitID].Visible = false;
                        e.Row.Cells[(int)PlayerGroupRowIndex.Active].Visible = false;

                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].Width = Unit.Percentage(30);
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].CssClass = "text-left";
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].Text = Localize("GroupName");
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].Width = Unit.Percentage(30);
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].CssClass = "text-left";
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].Text = Localize("GroupType");
                        e.Row.Cells[(int)PlayerGroupRowIndex.StartDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)PlayerGroupRowIndex.StartDate].CssClass = "text-left";
                        e.Row.Cells[(int)PlayerGroupRowIndex.StartDate].Text = Localize("StartDate");
                        e.Row.Cells[(int)PlayerGroupRowIndex.EndDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)PlayerGroupRowIndex.EndDate].CssClass = "text-left";
                        e.Row.Cells[(int)PlayerGroupRowIndex.EndDate].Text = Localize("EndDate");
                        e.Row.Cells[(int)PlayerGroupRowIndex.Status].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)PlayerGroupRowIndex.Status].CssClass = "text-left";
                        e.Row.Cells[(int)PlayerGroupRowIndex.Status].Text = Localize("Status");
                    }
                    break;
                case DataControlRowType.DataRow:
                    {
                        e.Row.Cells[(int)PlayerGroupRowIndex.No].Visible = false;
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupMasterID].Visible = false;
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].Visible = true;
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].Visible = true;
                        e.Row.Cells[(int)PlayerGroupRowIndex.ContactName].Visible = false;
                        e.Row.Cells[(int)PlayerGroupRowIndex.StartDate].Visible = true;
                        e.Row.Cells[(int)PlayerGroupRowIndex.EndDate].Visible = true;
                        e.Row.Cells[(int)PlayerGroupRowIndex.Status].Visible = true;
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupBenefitID].Visible = false;
                        e.Row.Cells[(int)PlayerGroupRowIndex.Active].Visible = false;

                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].Width = Unit.Percentage(30);
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].Width = Unit.Percentage(30);
                        e.Row.Cells[(int)PlayerGroupRowIndex.StartDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)PlayerGroupRowIndex.EndDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)PlayerGroupRowIndex.Status].Width = Unit.Percentage(10);

                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].CssClass = "text-left";
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].CssClass = "text-left";
                        e.Row.Cells[(int)PlayerGroupRowIndex.StartDate].CssClass = "text-left";
                        e.Row.Cells[(int)PlayerGroupRowIndex.EndDate].CssClass = "text-left";
                        e.Row.Cells[(int)PlayerGroupRowIndex.Status].CssClass = "text-left";

                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].ToolTip = e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].Text;
                        e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].ToolTip = e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].Text;
                        if (e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].Text.Length > 52)
                        {
                            e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].Text = $@"{e.Row.Cells[(int)PlayerGroupRowIndex.GroupName].Text.Substring(0, 50)}..";
                        }

                        if (e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].Text.Length > 52)
                        {
                            e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].Text = $@"{e.Row.Cells[(int)PlayerGroupRowIndex.GroupTypeName].Text.Substring(0, 50)}..";
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private List<GroupModel> GetUIPlayerGroups(bool isActive)
        {
            var objPlayerManager = new PlayerManager();
            var lstPlayerGroups = new List<PlayerGroupParticipationFlags>();
            var lstGroupModel = new List<GroupModel>();

            DateTime todaysDate = System.Data.SqlTypes.SqlDateTime.MinValue.Value;
            DateTime.TryParseExact(System.Data.SqlTypes.SqlDateTime.MinValue.Value.ToString(GlobalConstants.MM_DD_YYYY_DateFormat), GlobalConstants.MM_DD_YYYY_DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out todaysDate);
            lstPlayerGroups = objPlayerManager.GetPlayerGroupParticipationFlags(playerId: playerId, todayDate: todaysDate, isActive: isActive);

            if (lstPlayerGroups != null && lstPlayerGroups.Count > 0)
            {
                lstGroupModel = lstPlayerGroups.Select(x => new GroupModel
                {
                    GroupMasterID = x.GroupMasterID,
                    GroupName = x.GroupName,
                    GroupTypeName = x.GroupTypeName,
                    StartDate = x.GroupStartDate.ToString("d", CultureInfo.InvariantCulture),
                    EndDate = x.GroupEndDate.ToString("d", CultureInfo.InvariantCulture),
                    Status = isActive ? Globalize("Active") : Globalize("Inactive")
                }).ToList();
            }
            return lstGroupModel?.OrderBy(t => t.GroupName).ToList();
        }

        /// <summary>
        /// Handles the Click event of the btnRemovePlayerGroup control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRemovePlayerGroup_Click(object sender, EventArgs e)
        {
            BindCustomGrid(DBUtil.ListToDataTable<GroupModel>(PlayerGroups));
            PlayerValid playerValidStatus = PlayerInactiveStatus();
            if (!string.IsNullOrEmpty(playerValidStatus.ErrorMessage))
            {
                ShowInactivePlayerModal(playerValidStatus.ErrorMessage);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ManagePlayerGroups", "ShowWarningModalPatron();", true);
            }
        }
        protected void btnDialogCancel_Click(object sender, EventArgs e)
        {
            BindCustomGrid(DBUtil.ListToDataTable<GroupModel>(PlayerGroups));
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ManagePlayerGroups", "HideWarningModalPatron();", true);
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            string errorMessage;
            bool result = ApiHelper.RestApiAccess.DeletePlayerFromGroup(Convert.ToInt32(hdnSelectedGroupId.Value), Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]), out errorMessage);
            DateTime currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]));
            if (GridSelectedDateTime != null && GridSelectedDateTime <= currentPropertyDateTime.Date)
            {
                LoggingManager.WriteInfo("Starting process for for sending request for removing group benefits from player");
                GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
                benefitsAssignmentRequest.PropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
                benefitsAssignmentRequest.CurrentDate = currentPropertyDateTime;
                benefitsAssignmentRequest.UserID = (int)ApiHelper.SessionUserId;
                benefitsAssignmentRequest.PlayerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                benefitsAssignmentRequest.GroupMasterID = Convert.ToInt32(hdnSelectedGroupId.Value);
                benefitsAssignmentRequest.RemoveGroupBenefits = true;
                ApiHelper.RestApiAccess.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);
                LoggingManager.WriteInfo("Finished process for for sending request for removing group benefits from player");
            }
            ShowActionMessage(isAdd: false, result: result, message: errorMessage);
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ManagePlayerGroups", "HideWarningModalPatron();", true);
            BindPlayerAssociatedGroups(isResetErrorMessage: false);
        }
        protected void chkStatusChanged(object sender, EventArgs e)
        {
            BindPlayerAssociatedGroups();
        }
        #endregion Player's Groups

        #region Private Methods
        private PlayerValid PlayerInactiveStatus()
        {
            PlayerValid validResult = _objManager.IsPlayerValid(playerId, string.Empty);

            if (Session[GlobalConstants.DEFAULTPROP] != null)
            {
                _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
                var playerRestriction = _exclusionManager.GetPlayerRestriction(Convert.ToInt64(base.Session[GlobalConstants.DEFAULTPROP]), playerId,
                                                                           Restrictions.EnrollInGroup, DateTime.Now, _objGroupPermission.DAPOVERRIDE);
                if (playerRestriction != null)
                {
                    validResult.Dap = playerRestriction.IsRestricted;
                    validResult.ErrorMessage = playerRestriction.ExclusionPlan != null && !string.IsNullOrEmpty(playerRestriction.ExclusionPlan.ExclusionPlanName) ? string.Format(Globalize("ConfigurableExclusionMessage"), playerRestriction.ExclusionPlan.ExclusionPlanName) : string.Empty;
                }
                if (string.IsNullOrEmpty(validResult.ErrorMessage) && (validResult.Deceased || validResult.Merged || validResult.Archived))
                {
                    validResult.ErrorMessage = Globalize("NotAllowedAccountStatus");
                }
            }
            return validResult;
        }

        /// <summary>
        /// Shows the inactive player modal.
        /// </summary>
        /// <param name="ErrorMessage"></param>
        private void ShowInactivePlayerModal(string errorMessage)
        {
            errorMessage = errorMessage.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), errorMessage);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
        }

        private void ShowMessage(bool isAdd = true, bool isSuccess = true, string msg = "")
        {
            if (isAdd)
            {
                lblAddErrorMessage.Text = msg;
                lblAddErrorMessage.ForeColor = isSuccess ? Color.Green : Color.Red;
            }
            else
            {
                lblRemoveErrorMessage.Text = msg;
                lblRemoveErrorMessage.ForeColor = isSuccess ? Color.Green : Color.Red;
            }
            upDashboardGroup.Update();
        }

        private void ShowActionMessage(bool isAdd = true, bool result = true, string message = "")
        {
            if (!string.IsNullOrEmpty(message))
            {
                ShowMessage(isAdd: isAdd, isSuccess: false, msg: message);
                return;
            }
            if (isAdd)
            {
                if (result)
                {
                    ShowMessage(isAdd: true, isSuccess: true, msg: Localize("MSG_SUCCESS_ADD_PLAYER"));
                }
                else
                {
                    ShowMessage(isAdd: true, isSuccess: false, msg: Localize("MSG_ERROR_ADD_PLAYER"));
                }
            }
            else
            {
                if (result)
                {
                    ShowMessage(isAdd: false, isSuccess: true, msg: Localize("MSG_SUCCESS_REMOVE_PLAYER"));
                }
                else
                {
                    ShowMessage(isAdd: false, isSuccess: false, msg: Localize("MSG_ERROR_REMOVE_PLAYER"));
                }
            }
        }

        #endregion Private Methods
    }
}
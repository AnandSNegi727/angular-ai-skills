using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;

namespace ATI.Loyalty.WebApp
{
    public partial class DashboardPlayerGroups : BasePage
    {
        #region Variables, Properties & Objects
        IExclusionManager _exclusionManager;
        private readonly GroupManager _objManager = new GroupManager();
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;
        long playerId = 0;
        #endregion Variables, Properties & Objects

        protected void Page_Load(object sender, EventArgs e)
        {
            #region Permissions
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
                _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];

            if (Session[GlobalConstants.USERSESSIONDATA] != null)
                _objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];

            if (!_objGroupPermission.VIEWPLAYERGROUPSTAB)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Groups Disclaimers", "PumaMessage('" + msg + "', 'Groups');", true);
                return;
            }
            #endregion
            if (Session[GlobalConstants.PLAYERID] != null)
            {
                playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                btnAddToGroup.Enabled = uc_GroupSearchView.SelectedGroupMasterId > 0;
                upDashboardGroup.Update();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnRemovePlayerGroup control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRemovePlayerGroup_Click(object sender, EventArgs e)
        {
            
        }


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
                DateTime currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]));
                string errorMessage;
                var patron = new Patron()
                {
                    GroupMasterID = uc_GroupSearchView.SelectedGroupMasterId,
                    UniversalPlayerID = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]),
                    AddedDTO = currentPropertyDateTime,
                    IsRedeemer = false,
                    IsEarner = true,
                    IsDapOverrideGranted = _objGroupPermission.DAPOVERRIDE
                };
                var patrons = new List<Patron>() { patron };
                bool result = ApiHelper.RestApiAccess.AddPlayersToGroup(uc_GroupSearchView.SelectedGroupMasterId, patrons, out errorMessage);
                ShowActionMessage(isAdd: true, result, errorMessage);
            }
        }


        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //pnlOffer.Visible = false;
            //pnlPlayerOffer.Visible = true;
            //Session["PlayerOffer"] = null;
            //ClearOfferFiler();
            //BindGrid();
            //MasterOfferStore = new List<MasterOffer>();
        }

        protected void btnSearchAssignedOffer_Click(object sender, EventArgs e)
        {
            //PlayerRestriction playerRestriction = PlayerRestriction(playerId, PropertyId, Restrictions.IssueOffer, objGroupPermissionInfo.DAPOVERRIDE);
            //if (playerRestriction.IsRestricted || _Deceased || _Merge || Archived)
            //{
            //    ShowInactivePlayerModal(playerRestriction, _Merge, _Deceased, Archived);
            //}
            //else
            //{
            //    BindGrid();
            //}
        }
        protected void grid_GroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;
                hdnSelectedGroupId.Value =  row.Cells[1].Text;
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
                btnAddToGroup.Enabled = true;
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
                uc_GroupSearchView.SkipRecords = 2;
                uc_GroupSearchView.GroupMasterIds = new List<int> { 13, 176 };
                uc_GroupSearchView.btnSearchResult_Click(null, null);
            }
        }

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
                if(string.IsNullOrEmpty(validResult.ErrorMessage) && (validResult.Deceased || validResult.Merged || validResult.Archived))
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


        private void ShowMessage(bool isAdd, bool isSuccess, string msg)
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

        private void ShowActionMessage(bool isAdd, bool result, string message = "")
        {
            if (!string.IsNullOrEmpty(message))
            {
                ShowMessage(isAdd: isAdd, isSuccess: false, message);
                return;
            }
            if (isAdd)
            {
                if (result)
                {
                    ShowMessage(isAdd: true, isSuccess: true, Localize("MSG_SUCCESS_ADD_PLAYER"));
                   // ResetControl();
                }
                else
                {
                    ShowMessage(isAdd: true, isSuccess: false, Localize("MSG_ERROR_ADD_PLAYER"));
                }
            }
            else
            {
                if (result)
                {
                    ShowMessage(isAdd: false, isSuccess: true, Localize("MSG_SUCCESS_REMOVE_PLAYER"));
                    //ResetControl();
                }
                else
                {
                    ShowMessage(isAdd: false, isSuccess: false, Localize("MSG_ERROR_REMOVE_PLAYER"));
                }
            }
        }
    }
}
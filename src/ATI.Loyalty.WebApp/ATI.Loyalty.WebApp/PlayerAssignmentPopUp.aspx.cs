using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.Manager;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using ATI.Loyalty.WebApp.Resources;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerAssignmentPopUp : System.Web.UI.Page
    {
        #region Private Variables
        IExclusionManager _exclusionManager;
        GroupPermissionInfo _objGroupPermission;
        long _propertyId;
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        private const string DEFAULT_PROP = "DefaultProp";
        private const string UI_SELECTION_ERROR = "Please assign player to be earner or redeemer.";
        #endregion

        #region Protected Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (Session[GROUP_PERMISSIONS] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)base.Session[GROUP_PERMISSIONS];
            }
            if (!IsPostBack)
            {
                GetPlayerAssignmentDetails();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "closePopUp", "closePopUp();", true);
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                lblError.Visible = false;
                _propertyId = Convert.ToInt64(base.Session[DEFAULT_PROP]);
                List<PlayerInfo> searchPlayer = PlayerDAL.getPlayerInfo(Convert.ToString(txtPlayerID.Text.ToUpper().Trim()));
                PlayerRestriction restriction = IsExcluded(Restrictions.CorporateRewards, _propertyId, searchPlayer.First().PlayerId, _objGroupPermission.DAPOVERRIDE);

                if (!chkEarner.Checked && !chkRedeemer.Checked)
                {
                    lblError.Visible = true;
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = UI_SELECTION_ERROR;
                }
                else if (searchPlayer.Any() && (searchPlayer[0].IsPlayerMerged || new PlayerManager().PlayerDeceased(searchPlayer[0].PlayerId)))
                {
                    // Restriction for Merge Player
                    lblError.Visible = true;
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = Resource.Function_Permission_For_Status;
                }
                else if (searchPlayer.Any() && Session[DEFAULT_PROP] != null && restriction != null && restriction.IsRestricted)
                {
                    // Restriction for Excluded Player.
                    lblError.Visible = true;
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, restriction.ExclusionPlan.ExclusionPlanName);
                }
                else
                {
                    PlayerInfo plyerInfo = new PlayerInfo();
                    long CorporateRewardID = 0;
                    CorporateRewardManager mgr = new CorporateRewardManager();
                    plyerInfo.UniversalPlayerId = txtPlayerID.Text;
                    plyerInfo.IsRedeemer = chkRedeemer.Checked;
                    plyerInfo.IsEarner = chkEarner.Checked;
                    plyerInfo.IsActive = chkActive.Checked;
                    plyerInfo.UpdatedBy = ((SessionInfo)Session["UserSessionData"]).LoginName;
                    if ((Session["CorporateRewardID"] != null) && (Convert.ToInt64(Session["CorporateRewardID"].ToString()) > 0))
                    {
                        CorporateRewardID = Convert.ToInt64(Session["CorporateRewardID"].ToString());
                        string result = mgr.USP_UC_PL_CorporateRewardMapping_Insert(CorporateRewardID, plyerInfo);
                        if (result.ToUpper() != "SUCCESS")
                        {
                            lblError.Visible = true;
                            lblError.ForeColor = System.Drawing.Color.Red;
                            lblError.Text = result;
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "closePopUp", "closePopUp();", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #endregion

        #region Private Methods
        /// <summary>
        /// Determines whether the specified restriction is excluded.
        /// </summary>
        /// <param name="restriction">The restriction.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="overrideRestriction">if set to <c>true</c> [override restriction].</param>
        /// <returns></returns>
        private PlayerRestriction IsExcluded(Restrictions restriction, long propertyId, long playerId, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestriction = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestriction != null ? playerRestriction : new PlayerRestriction() { IsRestricted = false };
        }

        private void GetPlayerAssignmentDetails()
        {
            CorporateRewardInfo corpRewardInfo = new CorporateRewardInfo();
            CorporateRewardManager mgr = new CorporateRewardManager();
            long CorporateRewardID = 0;
            string UniversalPlayerID = string.Empty;
            string playerFullName = string.Empty;


            if (Session["CorporateRewardID"] != null)
            {
                CorporateRewardID = Convert.ToInt64(Session["CorporateRewardID"].ToString());
            }
            if (Session["Selected_CorporateReward_Player"] != null)
            {
                UniversalPlayerID = Session["Selected_CorporateReward_Player"].ToString().Trim();
            }
            if (Session["Selected_Player_FullName"] != null)
            {
                playerFullName = Session["Selected_Player_FullName"].ToString().Trim();
            }
            corpRewardInfo = mgr.GetPlayerCorporateRewardMapping(CorporateRewardID, UniversalPlayerID);

            //Populating UI fields
            txtPlayerID.Text = (corpRewardInfo.AssociatedPlayers != null && corpRewardInfo.AssociatedPlayers.Count > 0) ? corpRewardInfo.AssociatedPlayers[0].UniversalPlayerId.ToString() : UniversalPlayerID;
            txtPlayerName.Text = (corpRewardInfo.AssociatedPlayers != null && corpRewardInfo.AssociatedPlayers.Count > 0) ? corpRewardInfo.AssociatedPlayers[0].FIRSTNAME : playerFullName;
            chkActive.Checked = (corpRewardInfo.AssociatedPlayers != null && corpRewardInfo.AssociatedPlayers.Count > 0) ? corpRewardInfo.AssociatedPlayers[0].Active : true;
            chkEarner.Checked = (corpRewardInfo.AssociatedPlayers != null && corpRewardInfo.AssociatedPlayers.Count > 0) ? corpRewardInfo.AssociatedPlayers[0].IsEarner : false;
            chkRedeemer.Checked = (corpRewardInfo.AssociatedPlayers != null && corpRewardInfo.AssociatedPlayers.Count > 0) ? corpRewardInfo.AssociatedPlayers[0].IsRedeemer : false;
        }



        #endregion


    }
}
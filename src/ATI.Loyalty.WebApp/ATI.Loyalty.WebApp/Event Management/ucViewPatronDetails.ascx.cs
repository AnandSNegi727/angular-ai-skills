using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class ucViewPatronDetails : System.Web.UI.UserControl
    {
        #region Variable Declaration
        PlayerManager objPM = new PlayerManager();
        EventBlockManager _eventBlockManager = new EventBlockManager();
        GroupPermissionInfo _objGroupPermission;
        IExclusionManager _exclusionManager;
        long _propertyId = 0;
        #endregion

        #region Constants
        private const string DEFAULT_PROP = "DefaultProp";
        #endregion

        #region " Page Load"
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
            ResetControl();
        }

        #endregion

        #region " Control Events"
        protected void txtUniversalid_OnTextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalid.Text))
                {
                    if (txtUniversalid.Text.ToUpper().Trim() == Session["str_UniversalPlayerID"].ToString().Trim())
                    {
                        txtUniversalid.Text = string.Empty;
                        txtPlayerName.Text = string.Empty;
                        lblerror.Text = "Guest cannot be the same account number.";
                        return;
                    }
                    PlayerRestriction playerRestriction = new PlayerRestriction();
                    List<PlayerInfo>  searchPlayer = PlayerDAL.getPlayerInfo(txtUniversalid.Text.ToUpper().Trim());
                    if (searchPlayer != null && searchPlayer.Count > 0)
                    {
                        playerRestriction = GetPlayerRestriction(searchPlayer[0].PlayerProfileId, _propertyId, Restrictions.IssueEventBlockManagementReservations, _objGroupPermission.DAPOVERRIDE);
                    }
                    
                    if (searchPlayer != null && searchPlayer.Count > 0 && playerRestriction.IsRestricted)
                    {
                        lblerror.Text = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan.ExclusionPlanName);
                    }
                    else if (searchPlayer != null && searchPlayer.Count > 0 && searchPlayer[0].IsPlayerMerged)
                    {
                        lblerror.Text = "Merged Player. Please enter valid Player.";
                    }
                    else if (searchPlayer != null && searchPlayer.Count > 0 && objPM.PlayerDeceased(Convert.ToInt64(searchPlayer[0].PlayerProfileId)))
                    {
                        lblerror.Text = "Deceased Player. Please enter valid Player.";
                    }
                    else if (searchPlayer != null && searchPlayer.Count > 0 && objPM.IsTempPlayer(Convert.ToInt64(searchPlayer[0].PlayerProfileId)))
                    {
                        lblerror.Text = "Temp Player. Please enter valid Player.";
                    }
                    else if (searchPlayer != null && searchPlayer.Count > 0 && objPM.PlayerArchived(Convert.ToInt64(searchPlayer[0].PlayerProfileId)))
                    {
                        lblerror.Text = "Archived Player. Please enter valid Player.";
                    }
                    else if (searchPlayer != null && searchPlayer.Count > 0)
                    {
                        txtPlayerName.Text = searchPlayer[0].FIRSTNAME + " " + searchPlayer[0].LASTNAME;
                        lblerror.Text = string.Empty;
                        txtPlayerId.Text = searchPlayer[0].PlayerProfileId.ToString();
                    }
                    else
                    {
                        lblerror.Text = "Invalid Player. Please enter valid Player.";
                    }
                    if (!string.IsNullOrEmpty(lblerror.Text))
                    {
                        txtUniversalid.Text = string.Empty;
                        txtPlayerName.Text = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, GetType().Name, ex.ToString());
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string functionDeleteRow = "<script type='text/javascript'>if (hdnAllocationStatus.value != \"Picked Up\") { $(" + ((System.Web.UI.Control)sender).ClientID + ").closest(\"tr\").remove();}</script>";
            string status = ((this.Parent.Page).FindControl("hdnAllocationStatus") as HiddenField).Value;
            if (status.Equals("Picked Up", StringComparison.InvariantCultureIgnoreCase))
            {
                lblerror.Text = "Cannot delete with Picked up status.";
            }
            else 
            {
                var strGuid = ((System.Web.UI.Control)sender).ClientID.Replace("ucViewPatronDetails", "").Replace("_btnDelete", "").Replace("_", "-");

                Guid guid = new Guid();

                foreach (var val in ((ATI.Loyalty.WebApp.ViewPatronDetails)this.Parent.Page).GuestList)
                {
                    string key = val.Key.ToString();
                    if (key.Equals(strGuid, StringComparison.InvariantCultureIgnoreCase))
                    {
                        guid = val.Key;
                    }
                }
                ((ATI.Loyalty.WebApp.ViewPatronDetails)this.Parent.Page).GuestList.Remove(guid);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "functionDeleteRow", functionDeleteRow, false);
            }
        }
        #endregion

        #region " Public methods"
        public void BindGuest(GuestList objlist, string allocationStatus)
        {
            if (allocationStatus.Equals("Picked Up", StringComparison.InvariantCultureIgnoreCase))
            {
                txtUniversalid.Enabled = false;
                btnDelete.Enabled = false;
            }
            txtUniversalid.Text = objlist.UniversalPlayerID;
            txtPlayerName.Text = objlist.PlayerName;
            txtPlayerId.Text = objlist.PlayerID.ToString();
        }

        public void ResetControl()
        {
            string status = ((this.Parent.Page).FindControl("hdnAllocationStatus") as HiddenField).Value;
            if (Convert.ToString(Session["EventState"]).Equals("view", StringComparison.InvariantCultureIgnoreCase))
            {
                if (status.Equals("Picked Up", StringComparison.InvariantCultureIgnoreCase))
                {
                    txtUniversalid.Enabled = false;
                }
                else
                {
                    txtUniversalid.Enabled = true;
                }
            }
        }

        public long Save(long blockAllocationID, string strUserName)
        {
            long result = 0;
            try
            {
                if (!String.IsNullOrEmpty(txtPlayerId.Text))
                {
                    result = _eventBlockManager.InsertBlockAllocationGuest(Convert.ToInt64(txtPlayerId.Text), blockAllocationID, strUserName);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ucViewPatronDetails", ex.Message);
            }

            return result;
        }
        #endregion


        private PlayerRestriction GetPlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }
    }
}

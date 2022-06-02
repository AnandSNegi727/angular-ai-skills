using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Web.UI;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared;
using System.Reflection;
using ATI.Loyalty.WebApp.Resources;
using System.Drawing;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class LtFlagPopUp : BasePage
    {
        #region Variable Declaration
        long playerId = 0;
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        long _propertyId = 0;
        IExclusionManager _exclusionManager;
        bool isDap = false, isDeceased = false, isMergeVictim = false, isArchived = false;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                var isPlayerDapDeceasedMergedArchived = IsDapDeceasedMergedArchived(out var message);
                if (isPlayerDapDeceasedMergedArchived)
                {
                    BtnEditLt.Enabled = false;
                    lblMessage.Text = isDap ? message : Globalize("NotAllowedAccountStatus");
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void Initialize()
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermissionInfo = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (Session["PlayerId"] != null)
            {
                playerId = Convert.ToInt64(Session["PlayerId"].ToString());
            }
            if (Session["DefaultProp"] != null)
            {
                _propertyId = Convert.ToInt64(Session["DefaultProp"]);
            }
            BtnEditLt.Enabled = true;
            lblMessage.Text = string.Empty;
            lblMessage.Visible = false;
        }

        protected void Edit_Click(object sender, EventArgs e)
        {
            //Edit PlayerId ID Page needed
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "RedirectParent", "RedirectParent();", true);
        }

        /// <summary>
        /// Determines whether patron is dap deceased or merge victim.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is dap deceased merge]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsDapDeceasedMergedArchived(out string message)
        {
            PlayerManager _objPlayerManager = new PlayerManager();
            MergeAccountInquiryManager _objMergeAccountInquiryManager = new MergeAccountInquiryManager();
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, _propertyId, Restrictions.EditPatronData, objGroupPermissionInfo.DAPOVERRIDE, out message);
            if (playerId != 0)
            {
                isDeceased = _objPlayerManager.PlayerDeceased(playerId);
                isArchived = _objPlayerManager.PlayerArchived(playerId);
                isMergeVictim = _objMergeAccountInquiryManager.IsPlayerMergeVictim(playerId);
                isDap = playerRestriction.IsRestricted;
            }

            return isDap || isDeceased || isMergeVictim || isArchived;
        }

        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction, out string message)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestricted.ExclusionPlan != null ? playerRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
            return playerRestricted;
        }
    }
}
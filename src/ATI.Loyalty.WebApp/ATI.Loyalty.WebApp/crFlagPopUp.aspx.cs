using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Data;
using System.Reflection;
using System.Web.UI;
using ATI.Loyalty.WebApp.Resources;
using System.Drawing;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.WebApp
{
    public partial class crFlagPopUp : BasePage
    {
        #region Variable Declarations
        long playerId = 0;
        long _propertyID = 0;
        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        PropertyDAPPlanDAL objPropDapdal = new PropertyDAPPlanDAL();
        DataSet dsProp86 = new DataSet();
        IExclusionManager _exclusionManager;
        bool isDap = false, isDeceased = false, isMergeVictim = false, isArchived = false;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                var isPlayerDapDeceasedMergedArchived = IsDapDeceasedMergedArchived(out var message);
                grdProperties.Visible = true;
                if (isPlayerDapDeceasedMergedArchived)
                {
                    grdProperties.Visible = false;
                    BtnEditCr.Enabled = false;
                    lblMessage.Text = isDap ? message : Globalize("NotAllowedAccountStatus");
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Red;
                }
                else
                {
                    var _propertyDAL = new PropertyDAL();
                    var lstPropertyPlayerFlagInfo = _propertyDAL.GetAllPlayerRelatedProperties(playerId, PlayerFlagType.Credit.GetDescription());
                    grdProperties.DataSource = lstPropertyPlayerFlagInfo;
                    grdProperties.DataBind();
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
                _propertyID = Convert.ToInt64(Session["DefaultProp"]);
            }
            BtnEditCr.Enabled = true;
            lblMessage.Text = string.Empty;
            lblMessage.Visible = false;
        }

        protected void Edit_Click(object sender, EventArgs e)
        {
            //Edit PlayerId ID Page needed
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "RedirectParent", "RedirectParent();", true);
        }

        /// <summary>
        /// Determines whether [is dap deceased merge].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is dap deceased merge]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsDapDeceasedMergedArchived(out string message)
        {
            PlayerManager _objPlayerManager = new PlayerManager();
            MergeAccountInquiryManager _objMergeAccountInquiryManager = new MergeAccountInquiryManager();
            PlayerRestriction playerRestriction = GetPlayerRestriction(playerId, _propertyID, Restrictions.EditPatronData, objGroupPermissionInfo.DAPOVERRIDE, out message);
            if (playerId != 0)
            {
                isDeceased = _objPlayerManager.PlayerDeceased(playerId);
                isArchived = _objPlayerManager.PlayerArchived(playerId);
                isMergeVictim = _objMergeAccountInquiryManager.IsPlayerMergeVictim(playerId);
                isDap = playerRestriction.IsRestricted;
            }

            return isDap || isDeceased || isMergeVictim || isArchived;
        }

        private PlayerRestriction GetPlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction, out string message)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestricted.ExclusionPlan != null ? playerRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
            return playerRestricted;
        }
    }
}
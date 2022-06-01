using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Data;
using System.Web.UI;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Business.Manager.Interface;
using System.Reflection;

namespace ATI.Loyalty.WebApp
{
    public partial class IdExpiredPopup : System.Web.UI.Page
    {
        #region Variable Declaration
        long playerId = 0;
        long _propertyId = 0;
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        IExclusionManager _exclusionManager;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermissionInfo = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if(Session["DefaultProp"] != null)
                {
                    _propertyId = Convert.ToInt64(Session["DefaultProp"]);
                }
                if (Session["PlayerId"] != null)
                {
                    playerId = Convert.ToInt64(Session["PlayerId"].ToString());

                    if (IsDapDeceasedMerge())
                    {
                        btnEdit.Enabled = false;
                    }
                }
            }
            catch (Exception ex) 
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }            
        }

        protected void Edit_Click(object sender, EventArgs e)
        {
            // Add/Edit PlayerId ID Page needed

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "RedirectParent", "RedirectParent();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
        }

        protected void btnIgnore_Click(object sender, EventArgs e)
        {
           
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
        }

        /// <summary>
        /// Determines whether patron is dap deceased or merge victim.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is dap deceased merge]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsDapDeceasedMerge()
        {
            bool _Dap = false, _Deceased = false, _MergeVictim = false;
            PlayerManager _objPlayerManager = new PlayerManager();
            MergeAccountInquiryManager _objMergeAccountInquiryManager = new MergeAccountInquiryManager();
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, _propertyId, Restrictions.EditPatronData, objGroupPermissionInfo.DAPOVERRIDE);
            if (playerId != 0)
            {
                _Deceased = _objPlayerManager.PlayerDeceased(playerId);
                _MergeVictim = _objMergeAccountInquiryManager.IsPlayerMergeVictim(playerId);
                _Dap = playerRestriction.IsRestricted;
            }

            return _Dap || _Deceased || _MergeVictim;
        }

        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.HALOCoreCnnString);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }
    }
}
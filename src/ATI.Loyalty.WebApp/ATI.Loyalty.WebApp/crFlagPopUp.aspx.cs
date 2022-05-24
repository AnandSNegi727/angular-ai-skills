using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Shared;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.BUSINESS;
using HA.HALo.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Data;
using System.Reflection;
using System.Web.UI;

namespace HA.HALo.WebApp
{
    public partial class crFlagPopUp : System.Web.UI.Page
    {
        #region Variable Declarations
        long playerId = 0;
        long _propertyID = 0;
        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        PropertyDAPPlanDAL objPropDapdal = new PropertyDAPPlanDAL();
        DataSet dsProp86 = new DataSet();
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
                if (Session["PlayerId"] != null)
                {
                    playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                }

                if(Session["DefaultProp"] != null)
                {
                    _propertyID = Convert.ToInt64(Session["DefaultProp"]);
                }

                if ((objGroupPermissionInfo.EDITCREDITACCOUNT == true && !IsDapDeceasedMerge()) || Convert.ToBoolean(Session["IsCredit"]) || Convert.ToBoolean(Session["IsCreditOrLimited"]) || Convert.ToBoolean(Session["IsLimited"]))
                {
                    BtnEditCr.Visible = true;
                }
                else
                {
                    BtnEditCr.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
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
        private bool IsDapDeceasedMerge()
        {
            bool _Dap = false, _Deceased = false, _MergeVictim = false;
            PlayerManager _objPlayerManager = new PlayerManager();
            MergeAccountInquiryManager _objMergeAccountInquiryManager = new MergeAccountInquiryManager();
            PlayerRestriction playerRestriction = GetPlayerRestriction(playerId, _propertyID, Restrictions.EditPatronData, objGroupPermissionInfo.DAPOVERRIDE);
            if (playerId != 0)
            {
                _Deceased = _objPlayerManager.PlayerDeceased(playerId);
                _MergeVictim = _objMergeAccountInquiryManager.IsPlayerMergeVictim(playerId);
                _Dap = playerRestriction.IsRestricted;
            }
            
            return _Dap || _Deceased || _MergeVictim;
        }

        private PlayerRestriction GetPlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.HALOCoreCnnString);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }
    }
}
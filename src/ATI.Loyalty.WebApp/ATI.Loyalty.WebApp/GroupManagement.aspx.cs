using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupManagement : BasePage
    {
        private const string VIEWGROUPMANAGEMENT_PERMISSION = "VIEWGROUPMANAGEMENT";
        private const string GROUP_MANAGEMENT_TITLE_KEY = "GROUP_MANAGEMENT_TITLE";
        private const string GROUPPERMISSIONS = "GROUPPERMISSIONS";
        private const string USER_SESSION_DATA = "UserSessionData";
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {                
                if (this.ValidatePageOnInitialization(VIEWGROUPMANAGEMENT_PERMISSION, Localize(GROUP_MANAGEMENT_TITLE_KEY), ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    if (Session[GROUPPERMISSIONS] != null)
                    {
                        objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                        objGroupPermission = (GroupPermissionInfo)Session[GROUPPERMISSIONS];
                    }

                    if (!IsPostBack)
                    {                        
                    }
                }
                else
                {
                    this.OnErrorWhileLoadingPage();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void OnErrorWhileLoadingPage()
        {
            pnlGroupMgmt.Visible = false;
            pnlGroupMgmt.Enabled = false;
        }


        protected void groupsTab_OnClick(object sender, EventArgs e)
        {
            uc_GroupSearchView.Visible = true;
        }

        protected void masterOptionTab_OnClick(object sender, EventArgs e)
        {
            uc_GroupSearchView.Visible = false;
        }

        
        protected void btnAddGroup_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Cancel the Group Management.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void CancelGroupManagement(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void btnCopyGroups_Click(object sender, EventArgs e)
        {

        }

        protected void btnViewGroups_Click(object sender, EventArgs e)
        {

        }
    }
}
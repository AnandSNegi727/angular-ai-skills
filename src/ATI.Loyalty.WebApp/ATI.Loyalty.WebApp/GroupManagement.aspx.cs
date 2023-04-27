using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;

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
                    if (objGroupPermission.GROUPMANAGEMENT)
                    {
                        btnAddGroup.Visible = true;
                    }
                    if (!IsPostBack)
                    {
                        lblErrorMessage.Text = String.Empty;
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
            LinkActivationsAndPanelManagement("BtnGroups");
        }

        protected void masterOptionTab_OnClick(object sender, EventArgs e)
        {
            LinkActivationsAndPanelManagement("BtnMasterOptions");
        }


        protected void btnAddGroup_Click(object sender, EventArgs e)
        {
            Session["GroupMasterId"] = null;
            Session["GroupInfo"] = null;
            Response.Redirect("ManageGroupDefinition.aspx");
        }

        private void LinkActivationsAndPanelManagement(string selectedButton)
        {
            btnGroups.CssClass = "nav-link";
            btnMasterOptions.CssClass = "nav-link";
            btnAddGroup.Visible = false;
            pnlGroupSearch.Visible = false;
            pnlMasterOptions.Visible = false;
            switch (selectedButton)
            {
                case "BtnGroups":
                    Response.Redirect("GroupManagement.aspx");
                    break;

                case "BtnMasterOptions":
                    btnMasterOptions.AddCssClass("active");
                    pnlMasterOptions.Visible = true;
                    uc_MasterOption.InitialSetup();
                    break;
            }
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
            if (Session["CopiedGroupMasterIds"] != null && (List<int>)Session["CopiedGroupMasterIds"] != null && ((List<int>)Session["CopiedGroupMasterIds"]).Count > 0)
            {
                CopyGroupEntity copyGroupEntity = new CopyGroupEntity();
                copyGroupEntity.GroupMasterIds = (List<int>)Session["CopiedGroupMasterIds"];
                copyGroupEntity.DefaultPropertyDateTime = new DateTimeOffset(GetCurrentDefaultPropertyDateTime());
                try
                {
                    ApiHelper.RestApiAccess.CopyGroups(copyGroupEntity);
                    lblErrorMessage.Text = "Groups copied successfully";
                    lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteError(ex);
                    lblErrorMessage.Text = "Error in copying the groups. Kindly check logs for more details.";
                    lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        private DateTime GetCurrentDefaultPropertyDateTime()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);
            var currentPropertyDateTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propID);
            return currentPropertyDateTime;
        }
    }
}
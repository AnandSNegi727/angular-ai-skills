using System;
using System.Data;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System.Collections.Generic;
using System.Text;
using BUSINESS.Manager;
using Entity;
using BUSINESS;
using System.Reflection;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Resources;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// Player Transaction Limits User Interface Logic.
    /// </summary>
    /// <seealso cref="BasePage" />
    public partial class CompingGroupPermission : BasePage
    {

        #region Private constants
        /// <summary>
        /// The group permissions
        /// </summary>
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        /// <summary>
        /// The user session data
        /// </summary>
        private const string USER_SESSION_DATA = "UserSessionData";
        /// <summary>
        /// The login page
        /// </summary>
        private const string LOGIN_PAGE = "Login.aspx";
        /// <summary>
        /// The playerid
        /// </summary>
        private const string PLAYERID = "PlayerId";
        /// <summary>
        /// The login properties
        /// </summary>
        private const string LOGIN_PROPERTIES = "LoginProperties";
        /// <summary>
        /// The zero
        /// </summary>
        private const string ZERO = "0";

        /// <summary>
        /// The one
        /// </summary>
        private const string ONE = "1";

        /// <summary>
        /// The home page
        /// </summary>
        private const string HOME_PAGE = "Home.aspx";
        /// <summary>
        /// The adgroup name
        /// </summary>
        private const string ADGROUP_NAME = "ADGroupName";
        /// <summary>
        /// The adgroup identifier
        /// </summary>
        private const string ADGROUP_ID = "ADGroupID";

        /// <summary>
        /// The bg color
        /// </summary>
        private const string BG_COLOR = "bg-color";

        /// <summary>
        /// The tier adjustment tab name
        /// </summary>
        private const string TIER_ADJUSTMENT_TAB_NAME = "Tier";

        /// <summary>
        /// The entry adjustment limit tab name
        /// </summary>
        private const string ENTRY_ADJUSTMENT_LIMIT_TAB_NAME = "Entry";

        /// <summary>
        /// The bucket adjustment limit tab name
        /// </summary>
        private const string BUCKET_ADJUSTMENT_LIMIT_TAB_NAME = "Bucket";

        /// <summary>
        /// The comp limits tab name
        /// </summary>
        private const string COMP_LIMITS_TAB_NAME = "Comp";

        /// <summary>
        /// The award tab name
        /// </summary>
        private const string AWARD_TAB_NAME = "AwardAdjustmentBucket";

        private const string OUTLET_NAME = "OutletName";
        private const string OUTLET_ID = "OutletID";

        /// <summary>
        /// The tab css class
        /// </summary>
        private const string navLink = "nav-link";

        /// <summary>
        /// The tab css class
        /// </summary>
        private const string navLinkActive = "nav-link active";

        #endregion

        /// <summary>
        /// The object session information
        /// </summary>
        SessionInfo objSessionInfo;
        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {

            
            if (this.ValidatePageOnInitialization("FNCOMPINGGROUPPERMISSIONS", "Comping Group Permission", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    try
                    {
                        if (objSessionInfo != null)
                        {
                            Session[PLAYERID] = null;
                            AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                            DataSet dsADUserGroups = null;
                            if (objSessionInfo.GlobalPrivilege == false)
                            {
                                StringBuilder sb = (StringBuilder)Session[LOGIN_PROPERTIES];
                                dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                                if (objSessionInfo.lstActiveDirGrpInfo != null)
                                {
                                    ddlUsergrp.DataSource = objSessionInfo.lstActiveDirGrpInfo;
                                }
                            }
                            else
                            {
                                dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                            }
                            ddlUsergrp.DataSource = dsADUserGroups;
                            ddlUsergrp.DataTextField = ADGROUP_NAME;
                            ddlUsergrp.DataValueField = ADGROUP_ID;
                            ddlUsergrp.DataBind();
                        }

                        btnTier.Visible = objGroupPermission.FNTIERADJUSTLIMIT;
                        btnComp.Visible = objGroupPermission.FNCOMPINGGROUPPERMISSIONS;
                        btnBucket.Visible = objGroupPermission.FNBUCKETADJUSTLIMIT;
                        wdwConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                        hidValueChanged.Value = ZERO;
                        if (objGroupPermission.FNCOMPINGGROUPPERMISSIONS) btnComp_Click(null, null);
                        else if (objGroupPermission.FNBUCKETADJUSTLIMIT) btnBucket_Click(null, null);
                        else if (objGroupPermission.FNTIERADJUSTLIMIT) btnTier_Click(null, null);
                        else Response.Redirect(HOME_PAGE);
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(Resource.PAGE_LOAD, Resource.COMPING_GROUP_PERMISSIONS, ex.Message);
                    }

                }
            }
            lblTierLimitMsg.Text = string.Empty;
            lblCompLimitMsg.Text = string.Empty;            
            lblMessageAdjustmentLimit.Text = string.Empty;
            txtFilterGrid.Text = string.Empty;
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }


        #region Tier
        /// <summary>
        /// Binds the tier.
        /// </summary>
        private void BindTier()
        {
            TierConfigManager objTierConfigManager = new TierConfigManager();
            DataSet dsTier = new DataSet();
            dsTier = objTierConfigManager.GetTierConfigSliceDetals();
            ddlMaxTier.DataSource = dsTier;
            ddlMaxTier.DataTextField = "TierName";
            ddlMaxTier.DataValueField = "TierID";
            ddlMaxTier.DataBind();
        }

        /// <summary>
        /// Displays the tier.
        /// </summary>
        /// <param name="groupid">The groupid.</param>
        private void DisplayTier(long groupid)
        {
            List<UC_X_ADGroupMaxTierAdjustment> list = OutletDAL.UC_X_ADGroupMaxTierAdjustment_GetAll(groupid);
            if (list.Count > 0)
            {
                BindTier();
                if (ddlMaxTier.Items.FindByValue(list[0].MaxTierID.ToString()) != null)
                {
                    ddlMaxTier.SelectedValue = list[0].MaxTierID.ToString();
                    hidTierID.Value = list[0].ID.ToString();
                }
                else
                {
                    ddlMaxTier.Items.Insert(0, new ListItem("Select a Tier", "0"));
                    ddlMaxTier.SelectedValue = "0";
                    hidTierID.Value = "0";
                }
            }
            else
            {
                BindTier();
                ddlMaxTier.Items.Insert(0, new ListItem("Select a Tier", "0"));
                ddlMaxTier.SelectedValue = "0";
                hidTierID.Value = "0";
            }
        }
        /// <summary>
        /// Saves the tier.
        /// </summary>
        private void SaveTier()
        {
            if (ddlMaxTier.SelectedValue != "0")
            {
                OutletDAL.USP_ADGroupMaxTierAdjustment_Mrg(Convert.ToInt64(ddlUsergrp.SelectedValue), Convert.ToInt64(ddlMaxTier.SelectedValue), true, SessionUserId);
            }
        }

        protected void btnTierLimitSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlMaxTier.SelectedIndex == -1)
                    lblTierLimitMsg.Text = "Select Max Tier";
                else
                {
                    SaveTier();
                    DisplayTab();
                    lblTierLimitMsg.Text = "Information Saved!";
                    lblTierLimitMsg.ForeColor = System.Drawing.Color.Green;

                    hidValueChanged.Value = "0";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnTierLimitSave_Click", "CompingGroupPermission", ex.Message);

            }
        }

        protected void btnTierLimitCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Page.Request.Url.ToString(), true);
        }
        #endregion

        #region Entry

        #endregion

        #region ALL

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Page.Request.Url.ToString(), true);
        }
        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlUsergrp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlUsergrp_SelectedIndexChanged(object sender, EventArgs e)
        {
            wdwConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            DisplayTab();
        }
       

        protected void btnEntryLimitsCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Page.Request.Url.ToString(), true);

        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlMaxTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlMaxTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidValueChanged.Value = ONE;
        }      

        /// <summary>
        /// Handles the Click event of the btnCancel1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel1_Click(object sender, EventArgs e)
        {
            wdwConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }
        /// <summary>
        /// Handles the Click event of the btnCancel1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCopyMsgPop_Click(object sender, EventArgs e)
        {
            WebDlogCopyMsgPop.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }


        /// <summary>
        /// Handles the Click event of the btnOK1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOK1_Click(object sender, EventArgs e)
        {
            hidTabName.Value = hidNextTabName.Value;
            DisplayTab();
            wdwConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            hidValueChanged.Value = "0";
        }
        #endregion

        #region Tab
        /// <summary>
        /// Handles the Click event of the btnTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnTier_Click(object sender, EventArgs e)
        {
            hidNextTabName.Value = TIER_ADJUSTMENT_TAB_NAME;

            wdwConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            hidTabName.Value = hidNextTabName.Value;
            DisplayTab();
            hidValueChanged.Value = ZERO;

            //ConfirmDisplayTab();
        }
        /// <summary>
        /// Handles the Click event of the btnBucket control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnBucket_Click(object sender, EventArgs e)
        {
            hidNextTabName.Value = BUCKET_ADJUSTMENT_LIMIT_TAB_NAME;

            hidTabName.Value = hidNextTabName.Value;
            wdwConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

            DisplayTab();
            hidValueChanged.Value = ZERO;
            //ConfirmDisplayTab();
        }
        /// <summary>
        /// Handles the Click event of the btnAwardAdjustmentBucket control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAwardAdjustmentBucket_Click(object sender, EventArgs e)
        {
            hidNextTabName.Value = AWARD_TAB_NAME;
            wdwConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            hidTabName.Value = hidNextTabName.Value;
            DisplayTab();
            hidValueChanged.Value = ZERO;
            //ConfirmDisplayTab();          
        }


        /// <summary>
        /// Handles the Click event of the btnComp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnComp_Click(object sender, EventArgs e)
        {
            hidNextTabName.Value = COMP_LIMITS_TAB_NAME;
            wdwConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            hidTabName.Value = hidNextTabName.Value;
            DisplayTab();
            hidValueChanged.Value = ZERO;
            //ConfirmDisplayTab();
        }
        /// <summary>
        /// Handles the Click event of the btnEntry control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnEntry_Click(object sender, EventArgs e)
        {
            hidNextTabName.Value = ENTRY_ADJUSTMENT_LIMIT_TAB_NAME;
            wdwConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            hidTabName.Value = hidNextTabName.Value;
            DisplayTab();
            hidValueChanged.Value = ZERO;
        }

        /// <summary>
        /// Displays the tab.
        /// </summary>
        private void DisplayTab()
        {
            pnlTierLimit.Visible = pnlBucketLimit.Visible = pnlCompLimit.Visible = false;

            btnTier.CssClass = navLink;
            btnBucket.CssClass = navLink;
            btnComp.CssClass = navLink;            

            switch (hidTabName.Value)
            {
                case TIER_ADJUSTMENT_TAB_NAME:
                    pnlTierLimit.Visible = true;
                    btnTier.AddCssClass(navLinkActive);
                    DisplayTier(Convert.ToInt64(ddlUsergrp.SelectedValue));
                    break;
                case BUCKET_ADJUSTMENT_LIMIT_TAB_NAME:
                    pnlBucketLimit.Visible = true;
                    btnBucket.AddCssClass(navLinkActive);
                    DisplayBucket(Convert.ToInt64(ddlUsergrp.SelectedValue));
                    break;
                case COMP_LIMITS_TAB_NAME:
                    pnlCompLimit.Visible = true;
                    btnComp.AddCssClass(navLinkActive);
                    DisplayComp(Convert.ToInt64(ddlUsergrp.SelectedValue));
                    break;                
            }
        }       

        #endregion  

    }
}
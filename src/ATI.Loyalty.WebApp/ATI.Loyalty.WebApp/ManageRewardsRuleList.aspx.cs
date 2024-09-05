using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.DAL;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Rewards.Data.Rules;
using ATI.Loyalty.WebApp.Entity;
using System.Text.RegularExpressions;
using Infragistics.Web.UI.LayoutControls;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// Manage Rewards Rule List Class
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ManageRewardsRuleList : BasePage
    {
        #region Private Constants
        private const string RULE_STATUS = "RuleStatus";
        private const string VIEW_PROP_RULE_ONLY = "ViewPropRuleOnly";
        private const string INACTIVATE_PROP_RULE_ONLY = "InactivatePropRuleOnly";
        private const string INACTIVATE_ALL_RULE = "InactivateAllRule";
        private const string VIEW_ALL_RULES = "ViewAllRules";
        private const string ODS_RULE = "odsRule";
        private const string RULE_COPIED_SUCCESSMESSAGE = "Rule copied successfully.";
        private const string COPY_RULE_CONFIRMATIONMESSAGE = "Are you sure you want to copy rule \"{0}\"?";
        #endregion

        #region Private Variables
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        #endregion

        #region Page And Control Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {

            if (this.ValidatePageOnInitialization("BUILDRULES", "Manage Rewards Rule List", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {

                if (!Page.IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    btnActive_Click(null, null);
                }

                if (!objGroupPermission.BUILDPROPRULES && !objGroupPermission.BUILDRULES)
                {
                    btnAddRewardsRule.Visible = false;
                }
            }
            else
            {

                objGroupPermission.MANAGEACHIEVER = true;
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Handles the Click event of the btnActive control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidStatus.Value = Convert.ToInt64(RuleStatus.Active).ToString();
            DisplayGrid();
        }

        private void DisplayGrid()
        {
            RuleStatus one = (RuleStatus)Convert.ToInt64(hidStatus.Value);
            BindGrid(one);
            if (btnActive.CssClass.Contains("active"))
                btnActive.RemoveCssClass("active");
            if (btnPendingApproval.CssClass.Contains("active"))
                btnPendingApproval.RemoveCssClass("active");
            if (btnInDevelopment.CssClass.Contains("active"))
                btnInDevelopment.RemoveCssClass("active");
            if (btnInactive.CssClass.Contains("active"))
                btnInactive.RemoveCssClass("active");
            lblMessage.Text = string.Empty;

            switch (one)
            {
                case RuleStatus.Active:
                    btnActive.AddCssClass("active");
                    lblMessage.Text = (Convert.ToString(Request.QueryString["Mode"]) == "Copy") ? RULE_COPIED_SUCCESSMESSAGE : string.Empty;
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    break;
                case RuleStatus.InDevelopment:
                    btnInDevelopment.AddCssClass("active");
                    break;
                case RuleStatus.PendingApproval:
                    btnPendingApproval.AddCssClass("active");
                    break;
                case RuleStatus.Inactive:
                    btnInactive.AddCssClass("active");
                    break;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnbtnRewardsRuleEdit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnRewardsRuleEdit_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton btnEdit = sender as ImageButton;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            Rule one = (Rule)gridRecord.DataItem;
            Response.Redirect(string.Format("ManageRewardsRule.aspx?ID={0}", one.RuleID));

        }

        /// <summary>
        /// Handles the Click event of the btnbtnRewardsRuleDelete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnRewardsRuleDelete_Click(object sender, ImageClickEventArgs e)
        {
            Button btnEdit = sender as Button;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            Rule one = (Rule)gridRecord.DataItem;
            hdnRewardsId.Value = Convert.ToString(one.RuleID);
            String Ruletext = Convert.ToString(one.RuleString);
            lblconfirmText.Text = "Are you sure you want to Inactivate this Rewards Rule? Click Yes to Inactivate or No to Cancel.";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchRewardRuleListPopUp", "LaunchRewardRuleListPopUp('Manage Rewards Rules');", true);
        }

        /// <summary>
        /// Handles the Click event of the btnAddRewardsRule control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAddRewardsRule_Click(object sender, EventArgs e)
        {
            Session["RuleReadOnly"] = false;
            Response.Redirect(string.Format("ManageRewardsRule.aspx?ID=0"));
        }

        /// <summary>
        /// Handles the Click event of the btnPendingApproval control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPendingApproval_Click(object sender, EventArgs e)
        {
            hidStatus.Value = Convert.ToInt64(RuleStatus.PendingApproval).ToString();
            DisplayGrid();
        }

        /// <summary>
        /// Handles the Click event of the btnInDevelopment control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnInDevelopment_Click(object sender, EventArgs e)
        {
            hidStatus.Value = Convert.ToInt64(RuleStatus.InDevelopment).ToString();
            DisplayGrid();

        }

        /// <summary>
        /// Handles the Click event of the btnInactive control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidStatus.Value = Convert.ToInt64(RuleStatus.Inactive).ToString();
            DisplayGrid();

        }

        protected string EditIcon()
        {
            if (hidStatus.Value != Convert.ToInt64(RuleStatus.Active).ToString())
                return "~/Images/buttonEdit.png";
            else
                return "~/Images/buttonView.png";
        }

        /// <summary>
        /// Handles the Click event of the btnDD control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDD_Click(object sender, EventArgs e)
        {
            RulesDAL rulesDal = new RulesDAL();
            rulesDal.UpdateRuleSortOrder(Convert.ToInt64(hidTargetID.Value), Convert.ToInt64(this.hidSourceID.Value), true);
            this.wdgList.ClearDataSource();
            this.wdgList.DataSourceID = ODS_RULE;
            this.wdgList.DataBind();

        }

        /// <summary>
        /// Handles the Click event of the btnRewardsRuleEdit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRewardsRuleEdit_Click(object sender, EventArgs e)
        {
            Button btnEdit = sender as Button;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            Rule one = (Rule)gridRecord.DataItem;
            Session["RuleReadOnly"] = (hidStatus.Value == Convert.ToInt64(RuleStatus.Active).ToString());
            Response.Redirect(string.Format("ManageRewardsRule.aspx?ID={0}", one.RuleID));
        }

        /// <summary>
        /// Handles the Click event of the btnRewardsRuleCopy control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRewardsRuleCopy_Click(object sender, EventArgs e)
        {
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Rule one = (Rule)item.Row.DataItem;
            hdnRewardsId.Value = Convert.ToString(one.RuleID);
            hdnIsCopy.Value = "1";
            Session["RuleReadOnly"] = false;
            lblconfirmText.Text = string.Format(COPY_RULE_CONFIRMATIONMESSAGE, one.RuleName);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchRewardRuleListPopUp", "LaunchRewardRuleListPopUp('Manage Rewards Rules');", true);
        }

        /// <summary>
        /// Handles the Click event of the btnRewardsRuleDelete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRewardsRuleDelete_Click(object sender, EventArgs e)
        {
            Button btnEdit = sender as Button;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            Rule one = (Rule)gridRecord.DataItem;
            hdnRewardsId.Value = Convert.ToString(one.RuleID);
            hdnIsCopy.Value = "0";
            lblconfirmText.Text = "Are you sure you want to Inactivate this Rewards Rule? Click Yes to Inactivate or No to Cancel.";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchRewardRuleListPopUp", "LaunchRewardRuleListPopUp('Manage Rewards Rules');", true);
        }

        /// <summary>
        /// Handles the OnClick event of the btnYes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnYes_OnClick(object sender, EventArgs e)
        {
            if (hdnIsCopy.Value == "1")
            {
                Response.Redirect(string.Format("ManageRewardsRule.aspx?ID={0}&Mode=Copy", hdnRewardsId.Value));
            }
            else
            {
                RulesDAL rulesDal = new RulesDAL();
                rulesDal.DeleteRule(Convert.ToInt64(hdnRewardsId.Value), objSessionInfo.LoginName, false);
                BindGrid((RuleStatus)Convert.ToInt64(hidStatus.Value));
                hdnRewardsId.Value = "";
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "RefreshUrl", "RefreshUrl();", true);
        }

        /// <summary>
        /// Handles the OnClick event of the btnNo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNo_OnClick(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divRewardRuleListPopup');", true);
            lblconfirmText.Text = string.Empty;
            hdnRewardsId.Value = "";
        }

        /// <summary>
        /// InitializeRow of wdgList
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void wdgList_InitializeRow(object sender, RowEventArgs e)
        {
            if (e.Row.Items != null)
            {
                ImageButton btnRewardsRuleCopy = e.Row.Items[6].FindControl("btnRewardsRuleCopy") as ImageButton;
                if (btnRewardsRuleCopy != null && objGroupPermission != null)
                {
                    btnRewardsRuleCopy.Visible = objGroupPermission.BUILDPROPRULES || objGroupPermission.BUILDRULES;
                }
            }

        }
        #endregion

        /// <summary>
        /// Binds the grid.
        /// </summary>
        /// <param name="one">The one.</param>
        private void BindGrid(RuleStatus one)
        {
            Session[RULE_STATUS] = Convert.ToInt64(one);
            Session[VIEW_PROP_RULE_ONLY] = objGroupPermission.VIEWPROPREWARDSRULES && !objGroupPermission.VIEWREWARDSRULES;
            Session[INACTIVATE_PROP_RULE_ONLY] = objGroupPermission.INACTIVATEPROPRULES && !objGroupPermission.INACTIVATERULES;
            Session[INACTIVATE_ALL_RULE] = objGroupPermission.INACTIVATERULES;
            Session[VIEW_ALL_RULES] = objGroupPermission.VIEWREWARDSRULES;
            this.wdgList.ClearDataSource();
            this.wdgList.DataSourceID = ODS_RULE;
            this.wdgList.DataBind();
        }

    }
}
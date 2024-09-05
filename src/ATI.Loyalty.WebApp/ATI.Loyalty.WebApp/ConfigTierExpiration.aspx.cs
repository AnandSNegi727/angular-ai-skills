using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Doorman.Common;
using System.Data;
using Ati.Buckets.Models.BO;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigTierExpiration :BasePage
    {
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo objGroupPermission;
        ConfigTierExpirationRuleDAL dal = new ConfigTierExpirationRuleDAL();
        ICompItemExpirationDAL compItemExpirationDAL = new CompItemExpirationDAL();
        const string WEEKS = "Weeks";
        const string MONTHS = "Months";

        #region load init
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                
                if (this.ValidatePageOnInitialization("CONFIGURETIEREXPIRATION", "CONFIGURE TIER EXPIRATION", ref objGetSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        BindDropdownListForddl();
                        SearchTierExpirationRules();
                        OptionVisibilityOnConditional();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ConfigTierExpiration", ex.Message);
            }

            lblMessage.Text = string.Empty;
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion load init

        #region display
        private void SearchTierExpirationRules()
        {
            try
            {
                List<GiftedTierExpirationRuleEntity> list = dal.GetGiftedTierExpirationRuleList(-1);
                if (txtFilter.Text != string.Empty) list = list.FindAll(x => x.GiftedTierExpirationRuleName.ToLower().Contains(txtFilter.Text.ToLower()));

                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text))
                {
                    case ActiveFilter.Active:
                        list = list.FindAll(x => x.IsActive);
                        break;
                    case ActiveFilter.Inactive:
                        list = list.FindAll(x => !x.IsActive);
                        break;
                    case ActiveFilter.All:
                        break;
                }

                lstTierExpirationRules.DataSource = list;
                lstTierExpirationRules.DataTextField = "GiftedTierExpirationRuleName";
                lstTierExpirationRules.DataValueField = "GiftedTierExpirationRuleID";
                lstTierExpirationRules.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchTierExpirationRules", "ConfigTierExpiration", ex.Message);
            }

            ResetTierExpirationRule();
            pnlDefineExpiration.Enabled = false;
            btnSave.Visible = false;
        }

        private void ResetTierExpirationRule()
        {
            hidID.Value = "-1";
            txtTierExpirationRule.Text = string.Empty;
            txtMontDays.Text = string.Empty;
            chkActive.Checked = true;
            txtRunDays.Text = string.Empty;
            txtStartRollingTime.Text = string.Empty;
            ddlOptions.SelectedValue = "1";
            ddlOptions_SelectedIndexChanged(null, null);
        }

        private void BindDropdownListForddl()
        {
            List<TimePeriodEntity> lstTimePeriod = compItemExpirationDAL.GetTimePeriodOptions(false);
            if(lstTimePeriod != null && lstTimePeriod.Any())
            {
                lstTimePeriod = lstTimePeriod.Where(x => x.TimePeriod == "DD" || x.TimePeriod == "MM" || x.TimePeriod == "WK").ToList();
                lstTimePeriod = lstTimePeriod.OrderBy(x => x.SortOrder).ToList();
                ddlOptions.DataSource = lstTimePeriod;
                ddlOptions.DataTextField = "TimePeriodName";
                ddlOptions.DataValueField = "TimePeriodID";
                ddlOptions.DataBind();
            }            
        }


        private void DisplayTierExpirationRule(long tierExpirationRuleId)
        {
            ResetTierExpirationRule();
            GiftedTierExpirationRuleEntity one = dal.GetGiftedTierExpirationRuleList(tierExpirationRuleId)[0];
            hidID.Value = tierExpirationRuleId.ToString();
            txtTierExpirationRule.Text = one.GiftedTierExpirationRuleName;
            chkActive.Checked = one.IsActive;
            txtRunDays.Text = one.Frequency.ToString();
            ddlOptions.SelectedValue = one.TimePeriodID.ToString();
            ddlOptions_SelectedIndexChanged(null, null);
            SetMonthOrWeekDayValue(ddlOptions, one.Value);
            txtMontDays.Text = one.Value;
            txtStartRollingTime.Text = one.ScheduleTime.ToString();
           
        }      
        #endregion display

        #region events
       
        protected void lstTierExpirationRules_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayTierExpirationRule(Convert.ToInt64(lstTierExpirationRules.SelectedValue));
            pnlDefineExpiration.Enabled = true;
            btnSave.Visible = true;
        }
        #endregion events

        #region validation
        private bool IsRequired(TextBox one, string Msg)
        {
            if (one.Text == string.Empty)
            {
                lblMessage.Text = Msg + " is required";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidInt(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }

        private bool ValidTierExpirationRule()
        {
            if (IsRequired(txtTierExpirationRule, "Rule Name")) return false;
            if (IsInvalidInt(txtRunDays, "Frequency")) return false;
            if(txtMontDays.Visible)
            {
                if (IsInvalidInt(txtMontDays, "Count")) return false;
            }          
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDateTime(txtStartRollingTime, "At Time", lblMessage)) return false;
            return true;
        }

        #endregion validation

        #region filter
        enum ActiveFilter { Active, Inactive, All }
        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        private void ApplyListBoxFilter()
        {
            SearchTierExpirationRules();
        }

        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            ApplyListBoxFilter();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            ApplyListBoxFilter();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            ApplyListBoxFilter();
        }
        #endregion filter

        #region save cancel add delete
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidTierExpirationRule())
            {
                short ID = Convert.ToInt16(hidID.Value);
                GiftedTierExpirationRuleEntity tierExpirationRuleIdentity = new GiftedTierExpirationRuleEntity();
                tierExpirationRuleIdentity.IsActive = chkActive.Checked;
                tierExpirationRuleIdentity.GiftedTierExpirationRuleID = ID;
                tierExpirationRuleIdentity.GiftedTierExpirationRuleName = txtTierExpirationRule.Text;
                tierExpirationRuleIdentity.Frequency = Convert.ToInt16(txtRunDays.Text);
                tierExpirationRuleIdentity.Value = GetValue(ddlOptions);
                tierExpirationRuleIdentity.ScheduleTime = DateTime.Parse(txtStartRollingTime.Text).TimeOfDay;
                tierExpirationRuleIdentity.TimePeriodID = Convert.ToInt64(ddlOptions.SelectedValue);
                int loginUserId = Convert.ToInt32(Session["LoginUserId"]);
                tierExpirationRuleIdentity.UpdatedBy = loginUserId;
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                if (long.TryParse(querystringMenuId, out var menuIdValue) && menuIdValue != 0)
                {
                    tierExpirationRuleIdentity.MenuID = menuIdValue;
                }

                int saved = dal.InsertUpdateGiftedTierExpirationRule(tierExpirationRuleIdentity);                
                if (saved != 0)
                {
                    if(saved == -100)
                    {
                        lstTierExpirationRules.SelectedIndex = -1;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Text = "There can only be one active rule. Please inactivate the other rule.";
                    }
                    else if (ID != -1)
                    {
                        SearchTierExpirationRules();
                        lstTierExpirationRules.SelectedIndex = -1;
                        ResetTierExpirationRule();
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Gifted Tier Expiration Rule updated";                     
                    }
                    else
                    {
                        SearchTierExpirationRules();
                        lstTierExpirationRules.SelectedIndex = -1;
                        ResetTierExpirationRule();
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Gifted Tier Expiration Rule saved";
                    }
                }
                else
                {
                    lstTierExpirationRules.SelectedIndex = -1;
                    ResetTierExpirationRule();
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "Gifted Tier Expiration Rule not updated. Please try again.";
                }
            }
			else
			{
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private string GetValue(DropDownList ddlOptions)
        {
            string optionValue=null;
            switch(ddlOptions.SelectedItem.Text)
            {
                case MONTHS:
                     optionValue = txtMontDays.Text;
                    break;
                case WEEKS:
                     optionValue = ddlDays.SelectedValue;
                    break;
            }
            return optionValue;
        }
        private void SetMonthOrWeekDayValue(DropDownList ddlOptions, string value)
        {            
            switch (ddlOptions.SelectedItem.Text)
            {
                case MONTHS:
                    txtMontDays.Text=value;
                    break;
                case WEEKS:
                    ddlDays.SelectedValue= value;
                    break;
            }         
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstTierExpirationRules.SelectedIndex = -1;
            ResetTierExpirationRule();
            hidID.Value = "-1";
            pnlDefineExpiration.Enabled = false;
            btnSave.Visible = false;
        }

        protected void btnAddTierExpirationRule_Click(object sender, EventArgs e)
        {
            SearchTierExpirationRules();
            lstTierExpirationRules.SelectedIndex = -1;
            ResetTierExpirationRule();
            hidID.Value = "-1";
            pnlDefineExpiration.Enabled = true;
            btnSave.Visible = true;
        }
   
        #endregion save cancel add delete

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchTierExpirationRules();
        }

        protected void ddlOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            OptionVisibilityOnConditional();
        }

        private void OptionVisibilityOnConditional()
        {
            if (ddlOptions.SelectedItem.Text.Equals("Weeks", StringComparison.InvariantCultureIgnoreCase))
            {
                dvMnDys.Visible = false;
                dvddlDays.Visible = true;
            }
            else if (ddlOptions.SelectedItem.Text.Equals("Months", StringComparison.InvariantCultureIgnoreCase))
            {
                dvMnDys.Visible = true;
                dvddlDays.Visible = false;
            }
            else
            {
                dvMnDys.Visible = false;
                dvddlDays.Visible = false;
            }
        }
    }
}
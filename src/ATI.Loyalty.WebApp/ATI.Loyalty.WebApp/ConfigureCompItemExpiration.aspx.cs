using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.Messages.Request.Transactions;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using ClosedXML;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Doorman.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class CompItemExpiration : BasePage
    {
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo objGroupPermission;
        ICompItemExpirationDAL compItemExpirationDAL = new CompItemExpirationDAL();
        private List<OutletInfo> includedOutletInfo
        {
            get { return (List<OutletInfo>)ViewState["includedOutletInfo"]; }
            set { ViewState["includedOutletInfo"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
            
                if (this.ValidatePageOnInitialization("CONFIGURECOMPEXPIRATION", "Comp Item Expiration", ref objGetSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        ddlStatus.SelectedValue = "Active";
                        BindProperty();
                        BindDropdownListForddl(true, ddlOptions);
                        BindDropdownListForddl(true, ddlChangeName);
                        SearchCompItemExpirationRules();
                        //OptionVisibilityOnConditional();
                        ddlExpireComp_SelectedIndexChanged(null, null);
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

        private void BindDropdownListForddl(bool isHourReqired, DropDownList ddl)
        {
            List<TimePeriodEntity> lstTimePeriod = compItemExpirationDAL.GetTimePeriodOptions(isHourReqired);
            if (lstTimePeriod != null && lstTimePeriod.Any())
            {
                //if (!isHourReqired)
                //{
                //    lstTimePeriod = lstTimePeriod.Where(x => x.TimePeriod == "DD" || x.TimePeriod == "MM" || x.TimePeriod == "WK").ToList();
                //}
                lstTimePeriod = lstTimePeriod.OrderBy(x => x.SortOrder).ToList();
                ddl.DataSource = lstTimePeriod;
                ddl.DataTextField = "TimePeriodName";
                ddl.DataValueField = "TimePeriodID";
                ddl.DataBind();
            }
        }
        private void BindProperty()
        {
            PropertyManager propertyManager = new PropertyManager();
            List<ATI.Loyalty.Common.Shared.Property> lstProperty = new List<ATI.Loyalty.Common.Shared.Property>();
            lstProperty = propertyManager.GetAllProperties(true);
            lstProperty.OrderBy(x => x.PropertyName).ToList();
            lstProperty.Insert(0, new ATI.Loyalty.Common.Shared.Property { PropertyID = -1, PropertyName = "--Select Property--" });
            ddlExpireComp.DataSource = lstProperty;
            ddlExpireComp.DataTextField = "PropertyName";
            ddlExpireComp.DataValueField = "PropertyID";
            ddlExpireComp.DataBind();
        }
        private void SearchCompItemExpirationRules()
        {
            try
            {
                List<Ati.Buckets.Models.BO.CompItemExpiration.CompItemExpiration> list = compItemExpirationDAL.GetCompItemExpirationRuleList(null);
                if (txtFilter.Text != string.Empty) list = list.FindAll(x => x.CompItemExpirationRuleName.ToLower().Contains(txtFilter.Text.ToLower()));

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

                lstCompItemExp.DataSource = list;
                lstCompItemExp.DataTextField = "CompItemExpirationRuleName";
                lstCompItemExp.DataValueField = "CompItemExpirationRuleID";
                lstCompItemExp.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchCompItemExpirationRules", "ConfigureCompItemExpiration", ex.Message);
            }

            ResetCompItemExpirationRule();
            pnlCompItemExpiration.Enabled = false;
            btnSave.Visible = false;
        }
        private void ResetCompItemExpirationRule()
        {
            includedOutletInfo = new List<OutletInfo>();
            lstSelected.DataSource = new List<OutletInfo>();
            lstSelected.DataBind();
            lstUnselected.DataSource = new List<OutletInfo>();
            lstUnselected.DataBind();
            txtRuleName.Text = string.Empty;
            txtSelectedFilter.Text = string.Empty;
            txtUnSelectedFilter.Text = string.Empty;
            txtIn.Text = string.Empty;
            chkActive.Checked = true;
            txtRunDays.Text = string.Empty;
            txtStartRollingTime.Text = string.Empty;
            ddlOptions.SelectedValue = "1";
            ddlChangeName.SelectedValue = "1";
            ddlExpireComp.SelectedValue = "1";
            ddlExpireComp_SelectedIndexChanged(null, null);
        }

        //private void OptionVisibilityOnConditional()
        //{
        //    if (ddlOptions.SelectedItem.Text.Equals("Weeks", StringComparison.InvariantCultureIgnoreCase))
        //    {
        //        dvMnDys.Visible = false;
        //        dvddlDays.Visible = true;
        //    }
        //    else if (ddlOptions.SelectedItem.Text.Equals("Months", StringComparison.InvariantCultureIgnoreCase))
        //    {
        //        dvMnDys.Visible = true;
        //        dvddlDays.Visible = false;
        //    }
        //    else
        //    {
        //        dvMnDys.Visible = false;
        //        dvddlDays.Visible = false;
        //    }
        //}

        protected void lstCompItemExp_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lstCompItemExp.SelectedValue))
            {
                DisplayCompItemExpirationRule(Convert.ToInt64(lstCompItemExp.SelectedValue));
            }
            pnlCompItemExpiration.Enabled = true;
            btnSave.Visible = true;
        }
        private void DisplayCompItemExpirationRule(long compItemExpirationRuleId)
        {
            ResetCompItemExpirationRule();
            Ati.Buckets.Models.BO.CompItemExpiration.CompItemExpiration compItemExpirationRule = compItemExpirationDAL.GetCompItemExpirationRuleList((long?)compItemExpirationRuleId)[0];
            compItemExpirationRule.CompItemExpirationSchedule = compItemExpirationDAL.GetExpirationScheduleByExpirationRuleId(compItemExpirationRuleId);
            compItemExpirationRule.CompItemExpirationOutlets = compItemExpirationDAL.GetOutletsByExpirationRuleId(Convert.ToInt16(compItemExpirationRuleId));
            hidCompItemExpirationRuleID.Value = compItemExpirationRule.CompItemExpirationRuleID.ToString();
            hidCompItemExpirationScheduleID.Value = compItemExpirationRule.CompItemExpirationSchedule.CompItemExpirationScheduleID.ToString();
            txtRuleName.Text = compItemExpirationRule.CompItemExpirationRuleName;
            chkActive.Checked = compItemExpirationRule.IsActive;
            ddlExpireComp.SelectedValue = compItemExpirationRule.PropertyID.ToString();
            ddlChangeName.SelectedValue = compItemExpirationRule.TimePeriodID.ToString();
            txtIn.Text = compItemExpirationRule.Value.ToString();
            txtRunDays.Text = compItemExpirationRule.CompItemExpirationSchedule.Frequency.ToString();
            ddlOptions.SelectedValue = compItemExpirationRule.CompItemExpirationSchedule.TimePeriodID.ToString();
            // ddlOptions_SelectedIndexChanged(null, null);
            //if(dvMnDys.Visible)
            //{
            //    txtMontDays.Text = compItemExpirationRule.Value.ToString();
            //}
            //if(ddlDays.Visible)
            //{
            //    ddlDays.SelectedValue = compItemExpirationRule.Value.ToString();
            //}

            // ddlDays.SelectedValue = compItemExpirationRule.Value.ToString();
            txtStartRollingTime.Text = compItemExpirationRule.CompItemExpirationSchedule.ScheduleTime.ToString();
            List<OutletInfo> outletInfo = compItemExpirationDAL.GetOutletsByPropertyId(Convert.ToInt64(ddlExpireComp.SelectedValue));

            List<OutletInfo> outletInfoSelected = new List<OutletInfo>();

            foreach (var compItemExpirationOutlet in compItemExpirationRule.CompItemExpirationOutlets)
            {
                OutletInfo outlet = outletInfo.Where(x => x.OutletID == compItemExpirationOutlet.OutletID).FirstOrDefault();
                outletInfoSelected.Add(outlet);
            }

            lstSelected.DataSource = outletInfoSelected.OrderBy(x => x.OutletName);
            lstSelected.DataTextField = "OutletName";
            lstSelected.DataValueField = "OutletID";
            lstSelected.DataBind();
            if (outletInfo != null && outletInfo.Any())
            {
                lstUnselected.DataSource = outletInfo.Except(outletInfoSelected).ToList().OrderBy(x => x.OutletName);
                lstUnselected.DataTextField = "OutletName";
                lstUnselected.DataValueField = "OutletID";
                lstUnselected.DataBind();
            }
        }
        //protected void ddlOptions_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    OptionVisibilityOnConditional();
        //}
        #region validation
        private bool IsRequired(TextBox one, string Msg)
        {
            if (one.Text == string.Empty)
            {
                lblMessage.Text = Msg + " is required";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsValidProperty(DropDownList one, string Msg)
        {
            if (one.SelectedIndex == 0)
            {
                lblMessage.Text = Msg + " is required";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsValidOutlet(ListBox lstBox, string Msg)
        {
            if (lstBox.Items.Count > 0)
            {
                return false;
            }
            else
            {
                lblMessage.Text = Msg + " is required";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return true;
            }
        }
        private bool IsInvalidInt(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    return true;
                }
                return false;
            }
        }

        private bool ValidCompItemExpirationRule()
        {
            if (IsRequired(txtRuleName, "Rule Name")) return false;
            if (IsValidProperty(ddlExpireComp, "Property")) return false;
            if (IsValidOutlet(lstSelected, "At least one outlet")) return false;
            if (IsInvalidInt(txtRunDays, "Frequency")) return false;
            if (IsRequired(txtRunDays, "Schedule for Comp Item Expiration")) return false;
            if (IsRequired(txtIn, "Expired In field")) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDateTime(txtStartRollingTime, "At Time", lblMessage)) return false;
            return true;
        }

        #endregion validation
        #region save cancel add delete
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidCompItemExpirationRule())
            {
                bool isUpdate = (Convert.ToInt16(hidCompItemExpirationRuleID.Value) > 0);
                short ID = Convert.ToInt16(hidCompItemExpirationRuleID.Value);
                Ati.Buckets.Models.BO.CompItemExpiration.CompItemExpiration compItemExpirationRule = new Ati.Buckets.Models.BO.CompItemExpiration.CompItemExpiration();
                compItemExpirationRule.IsActive = chkActive.Checked;
                compItemExpirationRule.CompItemExpirationRuleID = ID;
                compItemExpirationRule.CompItemExpirationRuleName = txtRuleName.Text;
                compItemExpirationRule.Value = Convert.ToInt16(txtIn.Text);
                compItemExpirationRule.TimePeriodID = Convert.ToInt64(ddlChangeName.SelectedValue);
                compItemExpirationRule.PropertyID = Convert.ToInt64(ddlExpireComp.SelectedValue);
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                long.TryParse(querystringMenuId, out var menuIdValue);
                int loginUserId = Convert.ToInt32(Session["LoginUserId"]);
                compItemExpirationRule.MenuID = menuIdValue;
                compItemExpirationRule.UpdatedBy = loginUserId;
                compItemExpirationRule.CompItemExpirationOutlets = new List<Ati.Buckets.Models.BO.CompItemExpiration.CompItemExpirationOutlets>();

                for (int i = 0; i < lstSelected.Items.Count; i++)
                {
                    compItemExpirationRule.CompItemExpirationOutlets.Add(new Ati.Buckets.Models.BO.CompItemExpiration.CompItemExpirationOutlets() { OutletID = Convert.ToInt64(lstSelected.Items[i].Value) });
                }
                int compItemExpirationRuleId = compItemExpirationDAL.InsertUpdateCompItemExpirationRule(compItemExpirationRule);
                //save schedule data
                if (compItemExpirationRuleId > 0)
                {
                    compItemExpirationRule.CompItemExpirationSchedule = new Ati.Buckets.Models.BO.CompItemExpiration.CompItemExpirationSchedules();
                    if (isUpdate)
                    {
                        compItemExpirationRule.CompItemExpirationSchedule.CompItemExpirationScheduleID = Convert.ToInt16(hidCompItemExpirationScheduleID.Value);
                    }
                    compItemExpirationRule.CompItemExpirationSchedule.CompItemExpirationRuleID = Convert.ToInt16(compItemExpirationRuleId);
                    compItemExpirationRule.CompItemExpirationSchedule.Frequency = Convert.ToInt16(txtRunDays.Text);
                    compItemExpirationRule.CompItemExpirationSchedule.TimePeriodID = Convert.ToInt64(ddlOptions.SelectedValue);
                    compItemExpirationRule.CompItemExpirationSchedule.ScheduleTime = DateTime.Parse(txtStartRollingTime.Text).TimeOfDay;
                    int compItemExpirationScheduleId = compItemExpirationDAL.InsertCompItemExpirationSchedule(compItemExpirationRule.CompItemExpirationSchedule, loginUserId, menuIdValue, isUpdate);

                    //save outlets           
                    int compItemExpirationOutletId = compItemExpirationDAL.InsertCompItemExpirationOutlets(compItemExpirationRule.CompItemExpirationOutlets, Convert.ToInt16(compItemExpirationRuleId), loginUserId, menuIdValue);
                }

                if (compItemExpirationRuleId > 0)
                {
                    if (ID != -1)
                    {
                        SearchCompItemExpirationRules();
                        lstCompItemExp.SelectedIndex = -1;
                        ResetCompItemExpirationRule();
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Comp Item Expiration Rule updated";
                    }
                    else
                    {
                        SearchCompItemExpirationRules();
                        lstCompItemExp.SelectedIndex = -1;
                        ResetCompItemExpirationRule();
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Comp Item Expiration Rule saved";
                    }
                }
                else if (compItemExpirationRuleId == -100)
                {
                    lstCompItemExp.SelectedIndex = -1;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "There can only be one active rule for one outlet. Please inactivate the other rule.";
                }
                else
                {
                    lstCompItemExp.SelectedIndex = -1;
                    ResetCompItemExpirationRule();
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "Comp Item Expiration Rule not updated. Please try again.";
                }
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchCompItemExpirationRules();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstCompItemExp.SelectedIndex = -1;
            ResetCompItemExpirationRule();
            hidCompItemExpirationRuleID.Value = "-1";
            hidCompItemExpirationScheduleID.Value = "-1";
            btnSave.Visible = false;
            pnlCompItemExpiration.Enabled = false;
        }


        #endregion save cancel add delete      

        protected void btnCompItemExp_Click(object sender, EventArgs e)
        {
            SearchCompItemExpirationRules();
            lstCompItemExp.SelectedIndex = -1;
            ResetCompItemExpirationRule();
            hidCompItemExpirationRuleID.Value = "-1";
            hidCompItemExpirationScheduleID.Value = "-1";
            btnSave.Visible = true;
            pnlCompItemExpiration.Enabled = true;
        }

        protected void ddlExpireComp_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstUnselected.DataSource = new List<OutletInfo>();
            lstUnselected.DataBind();
            lstSelected.DataSource = new List<OutletInfo>();
            lstSelected.DataBind();
            List<OutletInfo> lstOutletInfo = compItemExpirationDAL.GetOutletsByPropertyId(Convert.ToInt64(ddlExpireComp.SelectedValue));
            lstUnselected.DataSource = lstOutletInfo.OrderBy(x => x.OutletName);
            lstUnselected.DataTextField = "OutletName";
            lstUnselected.DataValueField = "OutletID";
            lstUnselected.DataBind();
        }

        protected void imgAddOne_Click(object sender, EventArgs e)
        {
            for (int i = lstUnselected.Items.Count - 1; i >= 0; i--)
            {
                if (lstUnselected.Items[i].Selected)
                {
                    lstSelected.Items.Add(lstUnselected.Items[i]);
                    includedOutletInfo.Add(new OutletInfo() { OutletName = lstUnselected.Items[i].Text, OutletID = Convert.ToInt64(lstUnselected.Items[i].Value) });
                    lstSelected.ClearSelection();
                    lstUnselected.Items.Remove(lstUnselected.Items[i]);
                }
            }
        }

        protected void imgAddAll_Click(object sender, EventArgs e)
        {
            while (lstUnselected.Items.Count != 0)
            {
                for (int i = 0; i < lstUnselected.Items.Count; i++)
                {
                    lstSelected.Items.Add(lstUnselected.Items[i]);
                    includedOutletInfo.Add(new OutletInfo() { OutletName = lstUnselected.Items[i].Text, OutletID = Convert.ToInt64(lstUnselected.Items[i].Value) });
                    lstUnselected.Items.Remove(lstUnselected.Items[i]);
                }
            }
        }

        protected void imgRemoveOne_Click(object sender, EventArgs e)
        {
            for (int i = lstSelected.Items.Count - 1; i >= 0; i--)
            {
                if (lstSelected.Items[i].Selected)
                {
                    ListItem item = lstSelected.Items[i];
                    lstUnselected.Items.Add(item);
                    lstUnselected.ClearSelection();
                    lstSelected.Items.Remove(item);
                    includedOutletInfo.Remove(includedOutletInfo.Where(a => a.OutletID == Convert.ToInt64(item.Value)).FirstOrDefault());
                }
            }
        }

        protected void imgRemoveAll_Click(object sender, EventArgs e)
        {
            while (lstSelected.Items.Count != 0)
            {
                for (int i = 0; i < lstSelected.Items.Count; i++)
                {
                    lstUnselected.Items.Add(lstSelected.Items[i]);
                    lstSelected.Items.Remove(lstSelected.Items[i]);
                    includedOutletInfo = new List<OutletInfo>();
                }
            }
        }

    }
}
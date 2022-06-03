using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.Doorman.DAL;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.Common.Sql;

namespace ATI.Loyalty.WebApp
{

    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ManageDoormanCalendar : BasePage
    {

        #region " Private Constants"
        /// <summary>
        /// The manage doorman access rule
        /// </summary>
        private const string MANAGE_DOORMAN_ACCESS_RULE = "Manage Doorman Access Rule";
        /// <summary>
        /// The manage high volume period
        /// </summary>
        private const string MANAGE_HIGH_VOLUME_PERIOD = "Manage High Volume Period";
        /// <summary>
        /// The rule
        /// </summary>
        private const string RULE = "Rule";
        /// <summary>
        /// The manage doorman access cost
        /// </summary>
        private const string MANAGE_DOORMAN_ACCESS_COST = "Manage Doorman Access Cost";
        /// <summary>
        /// The manage override cost
        /// </summary>
        private const string MANAGE_OVERRIDE_COST = "Manage Override Cost";
        /// <summary>
        /// The cost
        /// </summary>
        private const string COST = "Cost";
        /// <summary>
        /// The doorman calendar manage access rule
        /// </summary>
        private const string DOORMAN_CALENDAR_MANAGE_ACCESS_RULE = "Doorman Calendar Control - Manage Access Rule";
        /// <summary>
        /// The doorman calendar manage peak cost
        /// </summary>
        private const string DOORMAN_CALENDAR_MANAGE_PEAK_COST = "Doorman Calendar Control - Manage Peak and Non-Peak Cost";
        /// <summary>
        /// The doorman calendar high volume
        /// </summary>
        private const string DOORMAN_CALENDAR_HIGH_VOLUME = "Doorman Calendar Control - High Volume Period";
        /// <summary>
        /// The doorman calendar override cost
        /// </summary>
        private const string DOORMAN_CALENDAR_OVERRIDE_COST = "Doorman Calendar Control - Override Cost";
        /// <summary>
        /// The doorman calendar manage doorman
        /// </summary>
        private const string DOORMAN_CALENDAR_MANAGE_DOORMAN = "Doorman Calendar Control - Manage Doorman";
        /// <summary>
        /// The doorman calendar manage tier
        /// </summary>
        private const string DOORMAN_CALENDAR_MANAGE_TIER = "Doorman Calendar Control - Manage Tier";
        /// <summary>
        /// The doorman calendar manage whitelist
        /// </summary>
        private const string DOORMAN_CALENDAR_MANAGE_WHITELIST = "Doorman Calendar Control - Manage Included List";
        #endregion

        #region " Private Variables"

        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo objGroupPermission;
        /// <summary>
        /// The object session information
        /// </summary>
        SessionInfo objSessionInfo;

        private readonly PropertyManager _objPropertyManager = new PropertyManager();
        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
        private static List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewInfo;


        /// <summary>
        /// The connection
        /// </summary>
        SqlDbConnectFactory conn;
        /// <summary>
        /// The month
        /// </summary>
        htmlMonth month = new htmlMonth();

        #endregion

        #region " Page Load"

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string doormancnn = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
                conn = new SqlDbConnectFactory(doormancnn);
                if (hidCurrentMonth.Value == "")
                {
                    hidCurrentMonth.Value = DateTime.Now.Date.ToString();
                }
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }
                if (!Page.IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    BindBucketName();

                    BindProperty();
                    BindRuleTier();

                    ddlLocation_SelectedIndexChanged(null, null);
                    ddlLounge_SelectedIndexChanged(null, null);

                    if (ddlLounge.SelectedIndex != -1)
                    {
                        BindMonth();
                    }
                    btnNormal_Click(null, null);
                    ddlLocation2_SelectedIndexChanged(null, null);
                    ddlLocationList_SelectedIndexChanged(null, null);
                    BindBuckets();
                }
                lblMessage.Text = "";
                lblMessage2.Text = "";
                lblMessageList.Text = "";
                lblMessageTier.Text = "";
                txtFilter.Text = "";
                txtFilterLounge.Text = "";
                txtFilterLoungeList.Text = "";
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageLoungeCalendar", ex.Message);
            }
        }

        #endregion

        #region " Private methods"
        /// <summary>
        /// Binds the name of the bucket.
        /// </summary>
        private void BindBucketName()
        {
            lblOffPeak.Text = string.Format(Localize("LblNonPeakTxt"));
            lblPeak.Text = string.Format(Localize("LblPeakTxt"));
            rblAccessType.Items[0].Text = "Bucket";
        }

        #region Tab Menu Event
        /// <summary>
        /// Resets the tab.
        /// </summary>
        private void ResetTab()
        {
            btnNormal.CssClass = Localize("CssClassNavLnk");
            btnManageDoorman.CssClass = Localize("CssClassNavLnk");
            btnOverride.CssClass = Localize("CssClassNavLnk");
            btnManageDoormanTier.CssClass = Localize("CssClassNavLnk");
            btnManageDoormanList.CssClass = Localize("CssClassNavLnk");
            pnlManageCost.Visible = false;
            pnlManageLounge.Visible = false;
            pnlManageTier.Visible = false;
            pnlManageList.Visible = false;
        }
        /// <summary>
        /// Displays the tab.
        /// </summary>
        private void DisplayTab()
        {
            if (rblAccessType.SelectedValue == "R")
            {
                btnNormal.Text = MANAGE_DOORMAN_ACCESS_RULE;
                btnOverride.Text = MANAGE_HIGH_VOLUME_PERIOD;
                btnOverrideDetail.Text = RULE;
            }
            else
            {
                btnNormal.Text = MANAGE_DOORMAN_ACCESS_COST;
                btnOverride.Text = MANAGE_OVERRIDE_COST;
                btnOverrideDetail.Text = COST;
            }
            pnlButtons.Visible = true;
            switch (hidActiveTab.Value)
            {
                case "Schedule":
                    pnlManageCost.Visible = true;
                    ddlLounge.Visible = true;
                    lblSelectLounge.Visible = true;
                    pnlRight.Visible = true;
                    pnlOverride.Visible = false;
                    pnlBasic.Visible = true;
                    if (rblAccessType.SelectedValue == "R")
                    {
                        pnlRule.Visible = true;
                        pnlNormal.Visible = false;
                        lblSubHeader.Text = DOORMAN_CALENDAR_MANAGE_ACCESS_RULE;

                    }
                    else
                    {
                        pnlRule.Visible = false;
                        pnlNormal.Visible = true;
                        lblSubHeader.Text = DOORMAN_CALENDAR_MANAGE_PEAK_COST;

                    }
                    setPermissions();
                    break;
                case "Override":
                    pnlManageCost.Visible = true;
                    ddlLounge.Visible = true;
                    lblSelectLounge.Visible = true;
                    pnlRight.Visible = true;
                    pnlOverride.Visible = true;
                    pnlBasic.Visible = false;
                    lblSubHeader.Text = (rblAccessType.SelectedValue == "R") ? DOORMAN_CALENDAR_HIGH_VOLUME : DOORMAN_CALENDAR_OVERRIDE_COST;
                    if (hidOverrideTab.Value == "Detail")
                    {
                        pnlOverSchedule.Visible = false;
                        if (rblAccessType.SelectedValue == "R")
                        {
                            pnlOverrideRule.Visible = true;
                            pnlOverrideCost.Visible = false;

                        }
                        else
                        {
                            pnlOverrideRule.Visible = false;
                            pnlOverrideCost.Visible = true;
                        }
                    }
                    else
                    {
                        pnlOverSchedule.Visible = true;
                        pnlOverrideRule.Visible = false;
                        pnlOverrideCost.Visible = false;
                    }
                    setPermissions();
                    break;
                case "Doorman":
                    pnlButtons.Visible = false;
                    pnlManageCost.Visible = true;
                    ddlLounge.Visible = false;
                    lblSelectLounge.Visible = false;
                    pnlBasic.Visible = false;
                    pnlRule.Visible = false;
                    pnlOverride.Visible = false;
                    pnlRight.Visible = false;
                    pnlManageLounge.Visible = true;
                    setPermissions();
                    break;
                case "Tier":
                    pnlButtons.Visible = false;
                    pnlManageCost.Visible = true;
                    ddlLounge.Visible = true;
                    lblSelectLounge.Visible = true;
                    pnlBasic.Visible = false;
                    pnlRule.Visible = false;
                    pnlOverride.Visible = false;
                    pnlRight.Visible = false;
                    pnlManageTier.Visible = true;
                    //pnlTierDetail.Visible = true;
                    setPermissions();
                    break;
                case "DoormanList":
                    pnlButtons.Visible = false;
                    pnlManageCost.Visible = true;
                    ddlLounge.Visible = false;
                    lblSelectLounge.Visible = false;
                    pnlBasic.Visible = false;
                    pnlRule.Visible = false;
                    pnlOverride.Visible = false;
                    pnlRight.Visible = false;
                    pnlManageList.Visible = true;
                    setPermissions();
                    break;

            }
        }

        /// <summary>
        /// Handles the Click event of the btnOverride control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOverride_Click(object sender, EventArgs e)
        {
            ResetTab();
            btnOverride.AddCssClass(Localize("CssClassNavLnkActive"));
            hidActiveTab.Value = Localize("hdValueOveride");           
            ddlLounge_SelectedIndexChanged(null, null);
            DisplayTab();
        }
        /// <summary>
        /// Handles the Click event of the btnNormal control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNormal_Click(object sender, EventArgs e)
        {
            ResetTab();
            btnNormal.AddCssClass(Localize("CssClassNavLnkActive"));
            hidActiveTab.Value = Localize("hdValueSchedule");
            DisplayTab();
        }


        /// <summary>
        /// Handles the Click event of the btnManageLounge control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnManageDoorman_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = DOORMAN_CALENDAR_MANAGE_DOORMAN;
            ResetTab();
            btnManageDoorman.AddCssClass(Localize("CssClassNavLnkActive"));
            hidActiveTab.Value = Localize("hdValueDoorman");
            DisplayTab();

            btnSaveLounge.Visible = false;
            if (lstLounge.SelectedItem != null)
            {
                if (lstLounge.SelectedItem.Enabled == true)
                {
                    btnSaveLounge.Visible = true;
                }
            }
        }
        /// <summary>
        /// Handles the Click event of the btnManageLoungeTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnManageDoormanTier_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = DOORMAN_CALENDAR_MANAGE_TIER;
            ResetTab();
            btnManageDoormanTier.AddCssClass(Localize("CssClassNavLnkActive"));
            BindTier();
            btnCancelTier_Click(null, null);
            hidActiveTab.Value = Localize("hdValueTier");
            DisplayTab();

            if (ddlLounge.Items.Count == 0)
                pnlManageTier.Enabled = false;
            else
                pnlManageTier.Enabled = true;
        }
        /// <summary>
        /// Handles the Click event of the btnManageLoungeList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnManageDoormanList_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = DOORMAN_CALENDAR_MANAGE_WHITELIST;
            ResetTab();
            btnManageDoormanList.AddCssClass(Localize("CssClassNavLnkActive"));
            hidActiveTab.Value = Localize("hdValueDoormanList");
            DisplayTab();
        }
        #endregion

        /// <summary>
        /// Displaymonthes this instance.
        /// </summary>
        private void displaymonth()
        {
            month.month = Convert.ToDateTime(hidCurrentMonth.Value);
            DoormanDAL dal = new DoormanDAL(conn);
            if (rblAccessType.SelectedValue == "R")
            {
                month.SetSchedule(new ScheduleObject());
                long loungeId = Convert.ToInt64(ddlLounge.SelectedValue == "" ? "0" : ddlLounge.SelectedValue);
                List<UC_X_LoungeOverrideTierRule> twos = dal.GetLoungeOverrideTierRule(Convert.ToInt64(ddlRuleTier.SelectedValue), loungeId);
                month.highvolumelist = twos;
            }
            else
            {
                long scheduleId = 0;
                if (hidLoungeScheduleID != null && hidLoungeScheduleID.Value.ToString(CultureInfo.InvariantCulture) != string.Empty)
                {
                    scheduleId = Convert.ToInt64(hidLoungeScheduleID.Value);
                }

                List<ScheduleObject> ones = dal.GetLoungeSchedule(scheduleId, null);
                var one = new ScheduleObject();
                if (ones.Count > 0)
                {
                    one = ones[0];
                }

                month.SetSchedule(one);
                long loungeId = Convert.ToInt64(ddlLounge.SelectedValue == "" ? "0" : ddlLounge.SelectedValue);
                List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, loungeId);
                month.overridelist = twos;
            }
            Literal1.Text = month.innerHtml();
            lblMonth.Text = string.Format("{0:MMMM yyyy}", month.month).ToUpper();
        }
        #endregion

        #region " Data for Cost and Override"

        /// <summary>
        /// Binds the month.
        /// </summary>
        private void BindMonth()
        {
            displaymonth();
        }

        /// <summary>
        /// Binds the property.
        /// </summary>
        private void BindProperty()
        {
            DoormanDAL dal = new DoormanDAL(conn);
            string adsgroup = Session["ADGroupList"] as string;
            List<LocationObject> list = dal.GetLocationList(adsgroup);
            ddlLocation.DataSource = list;
            ddlLocation.DataTextField = "PropertyName";
            ddlLocation.DataValueField = "PropertyID";
            ddlLocation.DataBind();
        }


        /// <summary>
        /// Binds the lounge.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        private void BindLounge(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> list = dal.GetLoungeList(null, PropertyID);
            ddlLounge.DataSource = list;
            ddlLounge.DataTextField = "Name";
            ddlLounge.DataValueField = "ID";
            ddlLounge.DataBind();

            if (list.Count == 0)
            {
                rblAccessType.Enabled = false;
                btnSave.Enabled = false;
                btnSaveTier.Enabled = false;
                dvuckets.Visible = false;
            }
            else
            {
                rblAccessType.Enabled = true;
                btnSave.Enabled = true;
                btnSaveTier.Enabled = true;
                dvuckets.Visible = true;
            }

        }

        /// <summary>
        /// Binds the schedule.
        /// </summary>
        /// <param name="one">The one.</param>
        private void BindSchedule(ScheduleObject one)
        {
            txtPeak.Text = string.Format("{0}", one.PeakPrice);
            txtOffPeak.Text = string.Format("{0}", one.OffPeakPrice);
            chkDay1.Checked = one.Monday;
            chkDay2.Checked = one.Tuesday;
            chkDay3.Checked = one.Wednesday;
            chkDay4.Checked = one.Thursday;
            chkDay5.Checked = one.Friday;
            chkDay6.Checked = one.Saturday;
            chkDay7.Checked = one.Sunday;
            hidLoungeScheduleID.Value = one.ScheduleID.ToString();
            ddlBuckets.SelectedIndex = ddlBuckets.Items.IndexOf(ddlBuckets.Items.FindByValue(one.BucketViewID.ToString()));           
            displaymonth();
        }

        /// <summary>
        /// Binds the override schedule.
        /// </summary>
        /// <param name="ones">The ones.</param>
        private void BindOverrideSchedule(List<OverrideScheduleObject> ones)
        {
            lstOverrideEvent.DataSource = ones;
            lstOverrideEvent.DataTextField = "Name";
            lstOverrideEvent.DataValueField = "OverrideScheduleID";
            lstOverrideEvent.DataBind();
            lstOverrideEvent1.DataSource = ones;
            lstOverrideEvent1.DataTextField = "Name";
            lstOverrideEvent1.DataValueField = "OverrideScheduleID";
            lstOverrideEvent1.DataBind();
            ResetOverride();
        }
        /// <summary>
        /// Binds the override tier rule list.
        /// </summary>
        /// <param name="ones">The ones.</param>
        private void BindOverrideTierRuleList(List<UC_X_LoungeOverrideTierRule> ones)
        {
            lstOverrideEvent.DataSource = ones;
            lstOverrideEvent.DataTextField = "Name";
            lstOverrideEvent.DataValueField = "ID";
            lstOverrideEvent.DataBind();
            lstOverrideEvent1.DataSource = ones;
            lstOverrideEvent1.DataTextField = "Name";
            lstOverrideEvent1.DataValueField = "ID";
            lstOverrideEvent1.DataBind();
            ResetOverride();
        }

        /// <summary>
        /// Resets the override.
        /// </summary>
        private void ResetOverride()
        {
            hidLoungeOverrideScheduleID.Value = "";
            hidLoungeOverrideTierRuleID.Value = "";
            txtEventName.Text = "";
            txtFrom.Text = "";
            txtTo.Text = "";
            txtCost.Text = "";
            ddlRuleTierO.SelectedIndex = -1;
            txtEarnedPointsO.Text = "";
            txtEarnedTripsCountO.Text = "";
            txtLostAmountO.Text = "";
            txtLostInDaysO.Text = "";
            txtDisplayPointsForTripsO.Text = "";
            txtCompanionsPerDayO.Text = "";
            btnDeleteEvent.Visible = false;
        }

        /// <summary>
        /// Resets the lounge.
        /// </summary>
        private void ResetLounge()
        {
            hidLoungeID.Value = "";
            txtLoungeName.Text = "";
            txtLoungeDescription.Text = "";
            txtNonGamingCompPrice.Text = "";
            txtRevenueCenter.Text = "";
            lblMessage2.Text = "";
            btnDeleteLounge.Visible = false;
            BindOutletList(Convert.ToInt64(ddlLocation.SelectedValue));
        }

        /// <summary>
        /// Resets the lounge list.
        /// </summary>
        private void ResetLoungeList()
        {
            chkListBasedAccess.Checked = false;
            rblFreeEntryWithListAccess.SelectedValue = "0";
            btnWhiteListCount.Text = "";
            btnBlackListCount.Text = "";
            pnlWhiteList.Enabled = false;
        }
        #endregion

        #region " Action for Cost and Override"
        /// <summary>
        /// Handles the Click event of the btnNext control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNext_Click(object sender, EventArgs e)
        {           
            hidCurrentMonth.Value = Convert.ToDateTime(hidCurrentMonth.Value).AddMonths(1).ToString();
            displaymonth();
        }
        /// <summary>
        /// Handles the Click event of the btnPrevious control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            hidCurrentMonth.Value = Convert.ToDateTime(hidCurrentMonth.Value).AddMonths(-1).ToString();
            displaymonth();
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlLocation control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLocation.SelectedIndex != -1)
            {
                BindLounge(Convert.ToInt64(ddlLocation.SelectedValue));

                if (ddlLounge.Items.Count == 0)
                {
                    pnlManageTier.Enabled = false;
                    pnlTierDetail.Visible = false;
                    lstTier.SelectedIndex = -1;
                }
                else
                    pnlManageTier.Enabled = true;

                ddlLounge_SelectedIndexChanged(null, null);

                ResetLounge();
                BindManageLounge(Convert.ToInt64(ddlLocation.SelectedValue));

                ResetLoungeList();
                BindManageLoungeList(Convert.ToInt64(ddlLocation.SelectedValue));

                if (hidLoungeScheduleID.Value != "")
                {
                    BindMonth();
                    btnNormal_Click(null, null);
                }
            }
        }
        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlLounge control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlLounge_SelectedIndexChanged(object sender, EventArgs e)
        {           
            btnSave.Enabled = true;
            if (ddlLounge.SelectedValue == string.Empty)
            {
                txtPeak.Text = string.Empty;
                txtOffPeak.Text = string.Empty;
                chkDay1.Checked = false;
                chkDay2.Checked = false;
                chkDay3.Checked = false;
                chkDay4.Checked = false;
                chkDay5.Checked = false;
                chkDay6.Checked = false;
                chkDay7.Checked = false;
                hidLoungeScheduleID.Value = string.Empty;
                month.SetSchedule(new ScheduleObject());
                displaymonth();
                btnSave.Enabled = false;
            }
            if (ddlLounge.SelectedIndex != -1)
            {
                pnlTierDetail.Visible = false;
                lstTier.SelectedIndex = -1;

                DoormanDAL dal = new DoormanDAL(conn);
                {
                    List<DoormanObject> oneL = dal.GetLoungeList(Convert.ToInt64(ddlLounge.SelectedValue), null);
                    hidAccessType.Value = oneL[0].AccessType;
                    rblAccessType.SelectedValue = hidAccessType.Value == "R" ? "R" : "C";
                }

                if (hidAccessType.Value == "R")
                {
                    dvuckets.Visible = false;
                    ddlRuleTier_SelectedIndexChanged(null, null);
                    DisplaySelectedOverrideTierRule();
                }
                else
                {
                    DisplaySelectedLoungeSchedule();
                    List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
                    BindOverrideSchedule(twos);
                    pnlRight.Visible = true;
                    dvuckets.Visible = true;
                }


                DisplayTab();
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the rblAccessType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void rblAccessType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblAccessType.SelectedValue == "R")
            {
                dvuckets.Visible = false;
                DisplaySelectedTierRule();
                DisplaySelectedOverrideTierRule();
            }
            else
            {
                dvuckets.Visible = true;
                DisplaySelectedLoungeSchedule();
            }
            DisplayTab();
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlRuleTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlRuleTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplaySelectedTierRule();
            displaymonth();
        }

        /// <summary>
        /// Displays the selected tier rule.
        /// </summary>
        private void DisplaySelectedTierRule()
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<UC_X_LoungeTierRule> ones = dal.GetLoungeTierRule(Convert.ToInt64(ddlRuleTier.SelectedValue), Convert.ToInt64(ddlLounge.SelectedValue));
            if (ones == null || ones.Count == 0)
            {
                BindTierRule(new UC_X_LoungeTierRule());
            }
            else
            {
                BindTierRule(ones[0]);
            }
        }
        /// <summary>
        /// Displays the selected override tier rule.
        /// </summary>
        private void DisplaySelectedOverrideTierRule()
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<UC_X_LoungeOverrideTierRule> ones = dal.GetLoungeOverrideTierRule(null, Convert.ToInt64(ddlLounge.SelectedValue));
            BindOverrideTierRuleList(ones);
        }

        /// <summary>
        /// Binds the tier rule.
        /// </summary>
        /// <param name="one">The one.</param>
        private void BindTierRule(UC_X_LoungeTierRule one)
        {
            hidLoungeTierRuleID.Value = one.ID.ToString();
            txtEarnedPoints.Text = string.Format("{0:N0}", one.EarnedPoints);
            txtEarnedTripsCount.Text = string.Format("{0:N0}", one.EarnedTripsCount);
            txtLostAmount.Text = string.Format("{0:N0}", one.LostAmount);
            txtLostInDays.Text = string.Format("{0:N0}", one.LostInDays);
            txtDisplayPointsForTrips.Text = string.Format("{0:N0}", one.DisplayPointsForTrips);
        }
        /// <summary>
        /// Binds the override tier rule.
        /// </summary>
        /// <param name="one">The one.</param>
        private void BindOverrideTierRule(UC_X_LoungeOverrideTierRule one)
        {
            hidLoungeOverrideTierRuleID.Value = one.ID.ToString();
            txtEventName.Text = one.Name;
            txtFrom.Text = string.Format("{0:MM/dd/yyyy hh:mm tt}", one.StartTime);
            txtTo.Text = string.Format("{0:MM/dd/yyyy hh:mm tt}", one.EndTime);
            btnDeleteEvent.Visible = true;
            ddlRuleTierO.SelectedValue = one.TierID.ToString();
            txtEarnedPointsO.Text = string.Format("{0:N0}", one.EarnedPoints);
            txtEarnedTripsCountO.Text = string.Format("{0:N0}", one.EarnedTripsCount);
            txtLostAmountO.Text = string.Format("{0:N0}", one.LostAmount);
            txtLostInDaysO.Text = string.Format("{0:N0}", one.LostInDays);
            txtDisplayPointsForTripsO.Text = string.Format("{0:N0}", one.DisplayPointsForTrips);
            txtCompanionsPerDayO.Text = string.Format("{0:N0}", one.CompanionsPerDay);
        }

        /// <summary>
        /// Displays the selected lounge schedule.
        /// </summary>
        private void DisplaySelectedLoungeSchedule()
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<ScheduleObject> ones = dal.GetLoungeSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
            ScheduleObject one;
            if (ones == null || ones.Count == 0)
            {
                one = new ScheduleObject();
                one.ScheduleID = 0;
                one.LoungeID = Convert.ToInt64(ddlLounge.SelectedValue);
                one.Name = ddlLounge.SelectedItem.Text;
                one.Description = one.Name;
                one.Monday = false;
                one.Tuesday = false;
                one.Wednesday = false;
                one.Thursday = false;
                one.Friday = false;
                one.Saturday = false;
                one.Sunday = false;
                one.PeakPrice = 0;
                one.OffPeakPrice = 0;
                one.Active = true;
                one.UpdatedBy = objSessionInfo.LoginName;
                one = dal.InsUpdLoungeSchedule(one);
                if (one == null)
                {
                    return;
                }
            }
            else
            {
                one = ones[0];
            }
            BindSchedule(one);
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstOverrideEvent control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstOverrideEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblAccessType.SelectedValue == "R")
            {
                hidLoungeOverrideTierRuleID.Value = lstOverrideEvent.SelectedValue;
                DoormanDAL dal = new DoormanDAL(conn);
                List<UC_X_LoungeOverrideTierRule> ones = dal.GetLoungeOverrideTierRule(null, null, Convert.ToInt64(hidLoungeOverrideTierRuleID.Value));
                BindOverrideTierRule(ones[0]);
            }
            else
            {
                hidLoungeOverrideScheduleID.Value = lstOverrideEvent.SelectedValue;
                DoormanDAL dal = new DoormanDAL(conn);
                List<OverrideScheduleObject> ones = dal.GetLoungeOverrideSchedule(Convert.ToInt64(hidLoungeOverrideScheduleID.Value), null);
                txtEventName.Text = ones[0].Name;
                txtFrom.Text = string.Format("{0:MM/dd/yyyy hh:mm tt}", ones[0].StartTime);
                txtTo.Text = string.Format("{0:MM/dd/yyyy hh:mm tt}", ones[0].EndTime);
                txtCost.Text = string.Format("{0:F0}", ones[0].Price);
            }
            btnDeleteEvent.Visible = true;

        }

        /// <summary>
        /// Handles the Click event of the btnAddEvent control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddEvent_Click(object sender, EventArgs e)
        {
            lstOverrideEvent.SelectedIndex = -1;
            ResetOverride();
        }
        /// <summary>
        /// Handles the Click event of the btnDeleteEvent control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDeleteEvent_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            if (rblAccessType.SelectedValue == "R")
            {
                UC_X_LoungeOverrideTierRule one = new UC_X_LoungeOverrideTierRule();
                one.ID = Convert.ToInt64(hidLoungeOverrideTierRuleID.Value);
                one.UpdatedBy = objSessionInfo.LoginName;
                if (dal.DelLoungeOverrideTierRule(one))
                {
                    List<UC_X_LoungeOverrideTierRule> twos = dal.GetLoungeOverrideTierRule(null, Convert.ToInt64(ddlLounge.SelectedValue));
                    BindOverrideTierRuleList(twos);
                    displaymonth();
                    lblMessage.Text = Localize("LblOverRideDelMsg");
                }
            }
            else
            {

                OverrideScheduleObject one = new OverrideScheduleObject();
                one.OverrideScheduleID = Convert.ToInt64(hidLoungeOverrideScheduleID.Value);
                one.UpdatedBy = objSessionInfo.LoginName;
                if (dal.DelLoungeOverrideSchedule(one))
                {
                    List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
                    BindOverrideSchedule(twos);
                    displaymonth();
                    lblMessage.Text = Localize("LblOverRideEventDelMsg");
                }
            }

        }
        /// <summary>
        /// Valids the override tier rule.
        /// </summary>
        /// <returns></returns>
        private bool ValidOverrideTierRule()
        {
            if (txtEventName.Text == "")
            {
                lblMessage.Text = Localize("TierRuleNameErrMsg");
                return false;
            }
            DateTime tmpStart;
            if (!DateTime.TryParse(txtFrom.Text, out tmpStart))
            {
                lblMessage.Text = Localize("TierRuleStDateErrMsg"); 
                return false;
            }
            DateTime tmpEnd;
            if (!DateTime.TryParse(txtTo.Text, out tmpEnd))
            {
                lblMessage.Text = Localize("TierRuleStEndErrMsg"); 
                return false;
            }

            DoormanDAL dal = new DoormanDAL(conn);
            List<UC_X_LoungeOverrideTierRule> twos = dal.GetLoungeOverrideTierRule(Convert.ToInt64(ddlRuleTierO.SelectedValue), Convert.ToInt64(ddlLounge.SelectedValue));
            foreach (UC_X_LoungeOverrideTierRule two in twos)
            {
                if (tmpStart > tmpEnd)
                {
                    lblMessage.Text = Localize("TierRuleStFrmTmErrMsg"); 
                    return false;
                }
                if ((hidLoungeOverrideTierRuleID.Value == "") || (two.ID != Convert.ToInt64(hidLoungeOverrideTierRuleID.Value)))
                {
                    if (tmpStart.Date <= two.StartTime.Date && tmpEnd.Date >= two.StartTime.Date)
                    {
                        lblMessage.Text = string.Format(Localize("TierRuleConflictErrMsg") , two.Name); 
                        return false;
                    }
                    if (two.StartTime.Date <= tmpStart.Date && two.EndTime.Date >= tmpStart.Date)
                    {
                        lblMessage.Text = string.Format(Localize("TierRuleConflictErrMsg"), two.Name); 
                        return false;
                    }
                }
            }
            if (Doorman.Common.Utility.IsValidDecimal(txtEarnedPointsO, Localize("EarnedPointsErrMsg"), lblMessage)) return false; 
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtEarnedTripsCountO, Localize("TripCountErrMsg"), lblMessage)) return false; 
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtLostAmountO, Localize("LoseDollarErrMsg"), lblMessage)) return false; 
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtLostInDaysO, Localize("SingleTripDaysErrMsg"), lblMessage)) return false; 
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtDisplayPointsForTripsO, Localize("DisplayPointsTripsErrMsg"), lblMessage)) return false; 
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtCompanionsPerDayO, Localize("GuestPerVisitErrMsg"), lblMessage)) return false; 
            return true;
        }
        /// <summary>
        /// Valids the tier rule.
        /// </summary>
        /// <returns></returns>
        private bool ValidTierRule()
        {
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtEarnedPoints, Localize("EarnedPointsErrMsg"), lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtEarnedTripsCount, Localize("TripCountErrMsg"), lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtLostAmount, Localize("LoseDollarErrMsg"), lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtLostInDays, Localize("SingleTripDaysErrMsg"), lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtDisplayPointsForTrips, Localize("DisplayPointsTripsErrMsg"), lblMessage)) return false;
            return true;
        }
        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            DoormanObject lounge = dal.GetLoungeList(Convert.ToInt64(ddlLounge.SelectedValue), null).FirstOrDefault();
            hidAccessType.Value = lounge.AccessType;
            lblMessage.ForeColor = System.Drawing.Color.Red;
            if (rblAccessType.SelectedValue == "R")
            {
                if (hidAccessType.Value != "R")
                {
                    lounge.Active = true;
                    lounge.AccessType = "R";
                    lounge.UpdatedBy = objSessionInfo.LoginName;
                    dal.InsUpdDelLounge(lounge);
                }
                if (hidActiveTab.Value ==  Localize("hdValueOveride"))
                {
                    if (ValidOverrideTierRule())
                    {
                        // Save Peak/OffPeak Value
                        UC_X_LoungeOverrideTierRule one = new UC_X_LoungeOverrideTierRule();
                        one.ID = hidLoungeOverrideTierRuleID.Value == "" ? 0 : Convert.ToInt64(hidLoungeOverrideTierRuleID.Value);
                        one.TierID = Convert.ToInt64(ddlRuleTierO.SelectedValue);
                        one.LoungeID = Convert.ToInt64(ddlLounge.SelectedValue);
                        one.Name = txtEventName.Text;
                        one.Description = txtEventName.Text;
                        one.StartTime = Convert.ToDateTime(txtFrom.Text);
                        one.EndTime = Convert.ToDateTime(txtTo.Text);
                        one.EarnedPoints = Convert.ToDecimal(txtEarnedPointsO.Text);
                        one.EarnedTripsCount = Convert.ToInt32(txtEarnedTripsCountO.Text);
                        one.LostAmount = Convert.ToDecimal(txtLostAmountO.Text);
                        one.LostInDays = Convert.ToInt32(txtLostInDaysO.Text);
                        one.DisplayPointsForTrips = Convert.ToInt32(txtDisplayPointsForTripsO.Text);
                        one.CompanionsPerDay = Convert.ToInt32(txtCompanionsPerDayO.Text);
                        one.Active = true;
                        one.UpdatedBy = objSessionInfo.LoginName;
                        long oneID = dal.InsUpdLoungeOverrideTierRule(one);
                        List<UC_X_LoungeOverrideTierRule> twos = dal.GetLoungeOverrideTierRule(null, Convert.ToInt64(ddlLounge.SelectedValue));
                        BindOverrideTierRuleList(twos);
                        displaymonth();
                        lblMessage.Text = Localize("OverrideRuleSaveMsg");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (ValidTierRule())
                    {
                        // Save Peak/OffPeak Value
                        UC_X_LoungeTierRule one = new UC_X_LoungeTierRule();
                        one.ID = hidLoungeTierRuleID.Value == "" ? 0 : Convert.ToInt64(hidLoungeTierRuleID.Value);
                        one.TierID = Convert.ToInt64(ddlRuleTier.SelectedValue);
                        one.LoungeID = Convert.ToInt64(ddlLounge.SelectedValue);
                        one.EarnedPoints = Convert.ToDecimal(txtEarnedPoints.Text);
                        one.EarnedTripsCount = Convert.ToInt32(txtEarnedTripsCount.Text);
                        one.LostAmount = Convert.ToDecimal(txtLostAmount.Text);
                        one.LostInDays = Convert.ToInt32(txtLostInDays.Text);
                        one.DisplayPointsForTrips = Convert.ToInt32(txtDisplayPointsForTrips.Text);
                        one.Active = true;
                        one.UpdatedBy = objSessionInfo.LoginName;
                        long oneID = dal.InsUpdLoungeTierRule(one);
                        displaymonth();
                        lblMessage.Text = Localize("AccessRuleSaveMsg");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
            else
            {
                if (hidAccessType.Value == "R" || rblAccessType.SelectedValue == "C")
                {
                    lounge.Active = true;
                    lounge.AccessType = "C";
                    lounge.UpdatedBy = objSessionInfo.LoginName;
                    dal.InsUpdDelLounge(lounge);
                }
                if (pnlOverride.Visible)
                {

                    // Save Override Events
                    if (ValidOverrideSchedule())
                    {
                        OverrideScheduleObject one = new OverrideScheduleObject();
                        if (hidLoungeOverrideScheduleID.Value == "")
                        {
                            one.OverrideScheduleID = 0;
                        }
                        else
                        {
                            one.OverrideScheduleID = Convert.ToInt64(hidLoungeOverrideScheduleID.Value);
                        }
                        one.Name = txtEventName.Text;
                        one.Description = txtEventName.Text;
                        one.LoungeID = Convert.ToInt64(ddlLounge.SelectedValue);
                        one.StartTime = Convert.ToDateTime(txtFrom.Text);
                        one.EndTime = Convert.ToDateTime(txtTo.Text);
                        one.Price = Convert.ToDecimal(txtCost.Text);
                        one.Active = true;
                        one.UpdatedBy = objSessionInfo.LoginName;
                        dal.InsUpdLoungeOverrideSchedule(one);
                        List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
                        BindOverrideSchedule(twos);
                        displaymonth();
                        lblMessage.Text = Localize("OverrideEventSaveMsg");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (ValidSchedule())
                    {
                        // Save Peak/OffPeak Value
                        ScheduleObject one = new ScheduleObject();
                        one.ScheduleID = Convert.ToInt64(hidLoungeScheduleID.Value);
                        one.LoungeID = Convert.ToInt64(ddlLounge.SelectedValue);
                        one.Name = ddlLounge.SelectedItem.Text;
                        one.Description = one.Name;
                        one.Monday = chkDay1.Checked;
                        one.Tuesday = chkDay2.Checked;
                        one.Wednesday = chkDay3.Checked;
                        one.Thursday = chkDay4.Checked;
                        one.Friday = chkDay5.Checked;
                        one.Saturday = chkDay6.Checked;
                        one.Sunday = chkDay7.Checked;
                        one.PeakPrice = Convert.ToDecimal(txtPeak.Text);
                        one.OffPeakPrice = Convert.ToDecimal(txtOffPeak.Text);
                        one.Active = true;
                        one.UpdatedBy = objSessionInfo.LoginName;
                        var bucket = ddlBuckets.Items.OfType<ListItem>().Where(r => r.Selected).ToList();
                        one.BucketViewID = Convert.ToInt16(bucket.Select(x => x.Value).FirstOrDefault());
                        one = dal.InsUpdLoungeSchedule(one);
                        if (one.ScheduleID <= 0)
                        {
                            lblMessage.Text = Localize("PeakNonPeakSaveErrMsg"); 

                        }
                        else
                        {
                            displaymonth();
                            lblMessage.Text = Localize("PeakNonPeakSaveMsg"); 
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                        }

                    }
                }
            }
        }
        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ddlLounge_SelectedIndexChanged(null, null);
        }

        /// <summary>
        /// Valids the schedule.
        /// </summary>
        /// <returns></returns>
        private bool ValidSchedule()
        {
            decimal tmp;
            if (!Decimal.TryParse(txtPeak.Text, out tmp))
            {
                lblMessage.Text = Localize("InvalidPeakPriceErrMsg"); 
                return false;
            }
            if (!Decimal.TryParse(txtOffPeak.Text, out tmp))
            {
                lblMessage.Text = Localize("InvalidOfPeakPriceErrMsg"); 
                return false;
            }
            return true;
        }
        /// <summary>
        /// Valids the override schedule.
        /// </summary>
        /// <returns></returns>
        private bool ValidOverrideSchedule()
        {
            if (txtEventName.Text == "")
            {
                lblMessage.Text = Localize("TierRuleNameErrMsg"); 
                return false;
            }
            decimal tmp;
            if (!Decimal.TryParse(txtCost.Text, out tmp))
            {
                lblMessage.Text = Localize("InvalidOverridCostErrMSg"); 
                return false;
            }
            DateTime tmpStart;
            if (!DateTime.TryParse(txtFrom.Text, out tmpStart))
            {
                lblMessage.Text = Localize("TierRuleStDateErrMsg"); 
                return false;
            }
            DateTime tmpEnd;
            if (!DateTime.TryParse(txtTo.Text, out tmpEnd))
            {
                lblMessage.Text = Localize("TierRuleStEndErrMsg"); 
                return false;
            }

            DoormanDAL dal = new DoormanDAL(conn);
            List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
            foreach (OverrideScheduleObject two in twos)
            {
                if (tmpStart > tmpEnd)
                {
                    lblMessage.Text = Localize("TierRuleStFrmTmErrMsg"); 
                    return false;
                }
                if ((hidLoungeOverrideScheduleID.Value == "") || (two.OverrideScheduleID != Convert.ToInt64(hidLoungeOverrideScheduleID.Value)))
                {
                    if (tmpStart.Date <= two.StartTime.Date && tmpEnd.Date >= two.StartTime.Date)
                    {
                        lblMessage.Text = string.Format(Localize("TierRuleConflictErrMsg"), two.Name); 
                        return false;
                    }
                    if (two.StartTime.Date <= tmpStart.Date && two.EndTime.Date >= tmpStart.Date)
                    {
                        lblMessage.Text = string.Format(Localize("TierRuleConflictErrMsg"), two.Name); 
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Handles the Click event of the btnOverrideDetail control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOverrideDetail_Click(object sender, EventArgs e)
        {
            hidOverrideTab.Value = Localize("hdDetail");
            DisplayTab();
        }
        #endregion

        #region " SET PERMISSIONS"

        /// <summary>
        /// Sets the permissions.
        /// </summary>
        private void setPermissions()
        {
            btnManageDoorman.Visible = objGroupPermission.EDITLOUNGES;
            btnManageDoormanTier.Visible = objGroupPermission.EDITLOUNGETIER;
            btnManageDoormanList.Visible = objGroupPermission.EDITLOUNGELIST;
            if (!pnlOverride.Visible)
            {
                if (!objGroupPermission.EDITLOUNGESCHEDULE)
                {
                    pnlNormal.Enabled = false;
                    btnSave.Enabled = false;
                }
                else
                {
                    pnlNormal.Enabled = true;
                    btnSave.Enabled = true;
                }
            }
            else
            {
                if (!objGroupPermission.EDITLOUNGEOVERRIDE)
                {
                    btnSave.Enabled = false;
                    pnlOverride.Enabled = false;
                    btnAddEvent.Enabled = false;
                    btnDeleteEvent.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    pnlOverride.Enabled = true;
                    btnAddEvent.Enabled = true;
                    btnDeleteEvent.Enabled = true;
                }
            }
        }

        #endregion

        #region " Action for Manage Lounges"
        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlLocation2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlLocation2_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindManageLounge(Convert.ToInt64(ddlLocation.SelectedValue));
            ResetLounge();
        }
        /// <summary>
        /// Binds the manage lounge.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        private void BindManageLounge(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> list = dal.GetLoungeList(null, PropertyID);
            lstLounge.DataSource = list;
            lstLounge.DataTextField = "Name";
            lstLounge.DataValueField = "ID";
            lstLounge.DataBind();
            lstLounge1.DataSource = list;
            lstLounge1.DataTextField = "Name";
            lstLounge1.DataValueField = "ID";
            lstLounge1.DataBind();
        }
        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstLounge control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstLounge_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidLoungeID.Value = lstLounge.SelectedValue;
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> ones = dal.GetLoungeList(Convert.ToInt64(hidLoungeID.Value), null);
            txtLoungeName.Text = ones[0].Name;
            txtNonGamingCompPrice.Text = string.Format("{0}", ones[0].NonGamingCompPrice);
            txtRevenueCenter.Text = ones[0].RevenueCenter;
            txtLoungeDescription.Text = ones[0].Description;
            ddlOutletList.SelectedValue = activeOutlet(ones[0].OutletID) ? ones[0].OutletID.ToString() : "0";
            hidAccessType.Value = ones[0].AccessType;
            btnSaveLounge.Visible = true;
            btnDeleteLounge.Visible = true;

        }

        /// <summary>
        /// Actives the outlet.
        /// </summary>
        /// <param name="outletId">The outlet identifier.</param>
        /// <returns></returns>
        protected bool activeOutlet(long outletId)
        {
            bool active = false;

            if (outletId < 1)
            {
                return false;
            }

            string outletIds = outletId.ToString();

            foreach (ListItem outlet in ddlOutletList.Items)
            {
                if (outlet.Value == outletIds)
                {
                    active = true;
                }
            }
            return active;
        }
        /// <summary>
        /// Handles the Click event of the btnDeleteLounge control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDeleteLounge_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);

            DoormanObject one = new DoormanObject();
            one.ID = Convert.ToInt64(hidLoungeID.Value);
            one.Active = false;
            one.UpdatedBy = objSessionInfo.LoginName;
            dal.InsUpdDelLounge(one);
            BindManageLounge(Convert.ToInt64(ddlLocation.SelectedValue));
            BindLounge(Convert.ToInt64(ddlLocation.SelectedValue));
            ddlLounge_SelectedIndexChanged(null, null);
            ResetLounge();
            lblMessage2.Text = Localize("DoormanDeletedMsg");
        }
        /// <summary>
        /// Handles the Click event of the btnSaveLounge control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSaveLounge_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            lblMessage2.ForeColor = System.Drawing.Color.Red;
            if (ValidLounge())
            {
                DoormanObject one = new DoormanObject();
                if (hidLoungeID.Value == "")
                {
                    one.ID = 0;
                }
                else
                {
                    one.ID = Convert.ToInt64(hidLoungeID.Value);
                }
                one.Name = txtLoungeName.Text;
                one.Description = txtLoungeDescription.Text;
                one.NonGamingCompPrice = Convert.ToDecimal(txtNonGamingCompPrice.Text);
                one.RevenueCenter = txtRevenueCenter.Text;
                one.Active = true;
                one.PropertyID = Convert.ToInt64(ddlLocation.SelectedValue);
                one.UpdatedBy = objSessionInfo.LoginName;
                one.OutletID = ddlOutletList.SelectedValue == "0" ? 0 : Convert.ToInt64(ddlOutletList.SelectedValue);
                dal.InsUpdDelLounge(one);
                BindManageLounge(Convert.ToInt64(ddlLocation.SelectedValue));
                BindLounge(Convert.ToInt64(ddlLocation.SelectedValue));
                ddlLocationList_SelectedIndexChanged(null, null);
                ddlLounge_SelectedIndexChanged(null, null);
                ResetLounge();
                DisplayTab();
                lblMessage2.Text = "Lounge Saved!";
                lblMessage2.ForeColor = System.Drawing.Color.Green;
            }
        }
        /// <summary>
        /// Handles the Click event of the btnAddLounge control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddLounge_Click(object sender, EventArgs e)
        {
            lstLounge.SelectedIndex = -1;
            ResetLounge();
            btnSaveLounge.Visible = true;

        }
        /// <summary>
        /// Valids the lounge.
        /// </summary>
        /// <returns></returns>
        private bool ValidLounge()
        {
            if (txtLoungeName.Text == "")
            {
                lblMessage2.Text = Localize("DoormanNameReqErrMsg"); 
                return false;
            }
            decimal tmp;
            if (!Decimal.TryParse(txtNonGamingCompPrice.Text, out tmp))
            {
                lblMessage2.Text =Localize("InvalidNonGamingCompPriceErrMSg");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Handles the Click event of the btnCancelLounge control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelLounge_Click(object sender, EventArgs e)
        {
            ddlLocation2_SelectedIndexChanged(null, null);
            btnSaveLounge.Visible = false;
        }
        #endregion

        #region " Manage Lounge Tier"
        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            long tierID = Convert.ToInt64(lstTier.SelectedValue);
            long propertyID = Convert.ToInt64(ddlLocation.SelectedValue);
            long loungeID = Convert.ToInt64(ddlLounge.SelectedValue);
            DoormanDAL dal = new DoormanDAL(conn);
            List<LoungeTier> list = dal.GetLoungeTier(null, tierID, propertyID, loungeID);
            if (list == null || list.Count() == 0)
            {
                chkFreeEntry.Checked = false;
                txtEntriesPerDay.Text = "0";
                txtCompanionsPerDay.Text = "0";
            }
            else
            {
                chkFreeEntry.Checked = list[0].FreeEntry;
                txtEntriesPerDay.Text = list[0].EntriesPerDay.ToString();
                txtCompanionsPerDay.Text = list[0].CompanionsPerDay.ToString();
            }
            pnlTierDetail.Visible = true;
        }
        /// <summary>
        /// Valids the tier.
        /// </summary>
        /// <returns></returns>
        private bool ValidTier()
        {
            if (txtEntriesPerDay.Text.Trim() == "0") return true;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtEntriesPerDay, Localize("GuestsperDayErrMsg"), lblMessageTier)) return false; 
            if (txtCompanionsPerDay.Text.Trim() == "0") return true;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtCompanionsPerDay, Localize("CompanionGuestsperDayErrMsg"), lblMessageTier)) return false; 
            return true;
        }
        /// <summary>
        /// Handles the Click event of the btnSaveTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSaveTier_Click(object sender, EventArgs e)
        {
            lblMessageTier.ForeColor = System.Drawing.Color.Red;
            if (ValidTier())
            {
                LoungeTier one = new LoungeTier();
                one.TierID = Convert.ToInt64(lstTier.SelectedValue);
                one.PropertyID = Convert.ToInt64(ddlLocation.SelectedValue);
                one.LoungeID = Convert.ToInt64(ddlLounge.SelectedValue);
                one.FreeEntry = chkFreeEntry.Checked;
                one.EntriesPerDay = Convert.ToInt32(txtEntriesPerDay.Text);
                one.CompanionsPerDay = Convert.ToInt32(txtCompanionsPerDay.Text);
                one.UpdatedBy = objSessionInfo.LoginName;
                DoormanDAL dal = new DoormanDAL(conn);
                if (dal.UpdLoungeTier(one))
                {
                    lblMessageTier.Text = Localize("TierSaveMsg"); 
                    lblMessageTier.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblMessageTier.Text = Localize("TierSaveErrMsg"); 
                }
            }
        }
        /// <summary>
        /// Handles the Click event of the btnCancelTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelTier_Click(object sender, EventArgs e)
        {
            pnlTierDetail.Visible = false;
            lstTier.SelectedIndex = -1;
        }
        /// <summary>
        /// Binds the tier.
        /// </summary>
        private void BindTier()
        {
            ExDAL dal = new ExDAL(conn);
            var list = dal.GetTierList();
            lstTier.DataSource = list;
            lstTier.DataTextField = "TierName";
            lstTier.DataValueField = "TierID";
            lstTier.DataBind();
        }
        /// <summary>
        /// Binds the rule tier.
        /// </summary>
        private void BindRuleTier()
        {
            ExDAL dal = new ExDAL(conn);
            var list = dal.GetTierList();
            ddlRuleTier.DataSource = list;
            ddlRuleTier.DataTextField = "TierName";
            ddlRuleTier.DataValueField = "TierID";
            ddlRuleTier.DataBind();
            ddlRuleTierO.DataSource = list;
            ddlRuleTierO.DataTextField = "TierName";
            ddlRuleTierO.DataValueField = "TierID";
            ddlRuleTierO.DataBind();
        }
        #endregion

        #region " Manage Lounge White/Black List"

        #region Display
        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlLocationList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlLocationList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLocation.SelectedIndex != -1)
            {
                BindManageLoungeList(Convert.ToInt64(ddlLocation.SelectedValue));
                ResetLoungeList();
                lstLoungeList_SelectedIndexChanged(null, null);
            }
        }
        /// <summary>
        /// Binds the outlet list.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        private void BindOutletList(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<Outlet> list = dal.GetOutletListActive(null, PropertyID);
            ddlOutletList.DataSource = list;
            ddlOutletList.DataTextField = "OutletName";
            ddlOutletList.DataValueField = "OutletID";
            ddlOutletList.DataBind();
            ddlOutletList.Items.Insert(0, new ListItem("Select Outlet", "0"));
        }
        /// <summary>
        /// Binds the manage lounge list.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        private void BindManageLoungeList(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> list = dal.GetLoungeList(null, PropertyID);
            lstLoungeList.DataSource = list;
            lstLoungeList.DataTextField = "Name";
            lstLoungeList.DataValueField = "ID";
            lstLoungeList.DataBind();
            lstLoungeList1.DataSource = list;
            lstLoungeList1.DataTextField = "Name";
            lstLoungeList1.DataValueField = "ID";
            lstLoungeList1.DataBind();
        }
        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstLoungeList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstLoungeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstLoungeList.SelectedItem != null)
            {
                long LoungeID = Convert.ToInt64(lstLoungeList.SelectedValue);
                LoungeListDAL dal = new LoungeListDAL();
                btnWhiteListCount.Text = dal.GetInvitedPlayersCount(LoungeID, false).ToString();
                txtBrowserWhitelist.Text = btnWhiteListCount.Text;
                txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
                btnBlackListCount.Text = dal.GetInvitedPlayersCount(LoungeID, true).ToString();
                txtBrowserBlacklist.Text = btnBlackListCount.Text;
                txtFindPlayerBlacklist.Text = btnBlackListCount.Text;

                LoungeAccess one = dal.GetLoungeAccess(LoungeID);
                chkListBasedAccess.Checked = one.ListBasedAccess;
                rblFreeEntryWithListAccess.SelectedValue = one.FreeEntryWithListAccess ? "1" : "0";
                chkListBasedAccess.Enabled = true;
                chkListBasedAccess_CheckedChanged(null, null);
                btnSaveList.Visible = true;
                btnCancelList.Visible = true;
            }
            else
            {
                ResetLoungeList();
                chkListBasedAccess.Enabled = false;
                pnlWhiteList.Enabled = false;
                pnlListOrTier.Enabled = false;
                btnSaveList.Visible = false;
                btnCancelList.Visible = false;
            }
        }
        /// <summary>
        /// Handles the Click event of the btnSaveList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSaveList_Click(object sender, EventArgs e)
        {
            lblMessageList.ForeColor = System.Drawing.Color.Red;
            if (lstLoungeList.SelectedItem != null)
            {
                long LoungeID = Convert.ToInt64(lstLoungeList.SelectedValue);
                LoungeListDAL dal = new LoungeListDAL();
                LoungeAccess one = new LoungeAccess();
                one.ID = LoungeID;
                one.ListBasedAccess = chkListBasedAccess.Checked;
                one.FreeEntryWithListAccess = rblFreeEntryWithListAccess.SelectedValue == "1";
                one.UpdatedBy = objSessionInfo.LoginName;
                dal.UpdateLoungeAccess(one);
                lblMessageList.Text = Localize("DoormanAccessUpdateMsg"); 
                lblMessageList.ForeColor = System.Drawing.Color.Green;
            }
        }
        /// <summary>
        /// Handles the Click event of the btnCancelList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelList_Click(object sender, EventArgs e)
        {
            lstLoungeList.SelectedIndex = -1;
            lstLoungeList_SelectedIndexChanged(null, null);
        }
        /// <summary>
        /// Handles the CheckedChanged event of the chkListBasedAccess control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkListBasedAccess_CheckedChanged(object sender, EventArgs e)
        {
            if (chkListBasedAccess.Checked)
            {
                pnlListOrTier.Enabled = true;
                pnlWhiteList.Enabled = true;
            }
            else
            {
                pnlListOrTier.Enabled = false;
                pnlWhiteList.Enabled = false;
            }
        }
        #endregion

        #region Add List
        /// <summary>
        /// Handles the Click event of the btnUploadAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnUploadAdd_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                StringBuilder displayString = new StringBuilder();
                string path = Server.MapPath(@"Uploads");
                
                //here prefix random to prevent duplicate file
                string actualFileName = Path.GetFileName(new Random().Next(0, 1000000).ToString("D6") + FileUpload1.PostedFile.FileName);
                string completeFilePath = Path.Combine(path, actualFileName);
                FileUpload1.SaveAs(completeFilePath);
                DataSet dsFileContent = new DataSet();
                dsFileContent = ExcelAsDataSet(completeFilePath, completeFilePath);

                //delete file now
                try
                {
                    File.Delete(completeFilePath);
                }
                catch(Exception) { }

                if (dsFileContent != null && dsFileContent.Tables.Count > 0  && dsFileContent.Tables[0] != null && dsFileContent.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsFileContent.Tables[0].Rows.Count; i++)
                    {
                        displayString.AppendLine((dsFileContent.Tables[0].Rows[i][0] != null ? dsFileContent.Tables[0].Rows[i][0].ToString().Trim() : string.Empty) + Environment.NewLine.ToString());
                    }

                    ProcessingUploadedFile(displayString.ToString());
                }

                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), "Pop", "$('#wdwUpload').modal('hide');", true);
            }
        }

        /// <summary>
        /// ExcelAsDataset to convert uploaded excel into dataset
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="filepath"></param>
        /// <returns>dataset</returns>
        private DataSet ExcelAsDataSet(string fileName, string filepath)
        {
            DataSet result = null;
            Excel.IExcelDataReader excelReader = null;
            if (fileName.ToLower().EndsWith(".xls"))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (fileName.ToLower().EndsWith(".xlsx"))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            if (excelReader != null)
            {
                excelReader.IsFirstRowAsColumnNames = true;
                result = excelReader.AsDataSet();
            }
            return result;
        }

        /// <summary>
        /// Processings the uploaded file.
        /// </summary>
        /// <param name="uploadfilecontent">The uploadfilecontent.</param>
        private void ProcessingUploadedFile(string uploadfilecontent)
        {
            if (lstLoungeList.SelectedItem != null)
            {
                long LoungeID = Convert.ToInt64(lstLoungeList.SelectedValue);
                string[] line = uploadfilecontent.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

                DoormanPatronsRun oneRun = new DoormanPatronsRun();
                oneRun.ListFile = FileUpload1.FileName;
                oneRun.LoungeID = LoungeID;
                oneRun.RunDate = DateTime.Now;
                oneRun.User = objSessionInfo.LoginName;

                LoungeListDAL dal = new LoungeListDAL();
                dal.BeginLoungeInvitedPatronsRun(oneRun);

                string externalPlayerID = string.Empty;
                foreach (string row in line)
                {
                    LoungePatrons one = new LoungePatrons();
                    one.BlackListed = (rbWhitelist.SelectedValue == "1");
                    one.LoungeID = oneRun.LoungeID;
                    one.InvitedDate = oneRun.RunDate;
                    one.RunID = oneRun.ID;
                    one.UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(row, out externalPlayerID);
                    dal.AddLoungeInvitedPatron(oneRun.ID, oneRun.LoungeID, one);
                }
                dal.CompleteLoungeInvitedPatronsRun(oneRun.ID);

                btnWhiteListCount.Text = dal.GetInvitedPlayersCount(LoungeID, false).ToString();
                txtBrowserWhitelist.Text = btnWhiteListCount.Text;
                txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
                btnBlackListCount.Text = dal.GetInvitedPlayersCount(LoungeID, true).ToString();
                txtBrowserBlacklist.Text = btnBlackListCount.Text;
                txtFindPlayerBlacklist.Text = btnBlackListCount.Text;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddList_Click(object sender, EventArgs e)
        {
            FileUpload1.Attributes.Clear();            
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Popup", "ShowAddList();", true);
            upnlwdwUpload.Update();
        }
        /// <summary>
        /// Handles the Click event of the btnUploadCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        
        #endregion

        #region Clear List
        /// <summary>
        /// Handles the Click event of the btnClearCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        
        /// <summary>
        /// Handles the Click event of the btnClearYes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClearYes_Click(object sender, EventArgs e)
        {
            if (lstLoungeList.SelectedItem != null)
            {
                long LoungeID = Convert.ToInt64(lstLoungeList.SelectedValue);

                LoungeListDAL dal = new LoungeListDAL();
                dal.ClearLoungeInvitedPatrons(LoungeID);
                btnWhiteListCount.Text = dal.GetInvitedPlayersCount(LoungeID, false).ToString();
                btnBlackListCount.Text = dal.GetInvitedPlayersCount(LoungeID, true).ToString();
                txtBrowserWhitelist.Text = btnWhiteListCount.Text;
                txtBrowserBlacklist.Text = btnBlackListCount.Text;
                txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
                txtFindPlayerBlacklist.Text = btnBlackListCount.Text;        
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), "Popup", "$('#wdwClear').modal('hide');", true);
                UpwdwClear.Update();               
            }
        }
        /// <summary>
        /// Handles the Click event of the btnClearList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClearList_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Popup", "ShowClearList();", true);            
            UpwdwClear.Update();            
        }
        #endregion

        #region Add Player   
        
        /// <summary>
        /// Handles the Click event of the btnAddPlayer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddPlayer_Click(object sender, EventArgs e)
        {
            txtAddPlayerPlayerID.Text = "";
            imgAddPlayer.Visible = false;
            btnAddPlayerSave.Visible = true;
            lblAddPlayerMessage.Text = "";            
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Popup", "ShowAddPlayer();", true);
            pnlwdwAddPlayer.Update();
            
        }
        /// <summary>
        /// Handles the Click event of the btnAddPlayerSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddPlayerSave_Click(object sender, EventArgs e)
        {
            lblAddPlayerMessage.ForeColor = System.Drawing.Color.Red;
            if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtAddPlayerPlayerID, "Player ID", lblAddPlayerMessage)) return;
            if (lstLoungeList.SelectedItem != null)
            {
                string externalPlayerID = string.Empty;
                long LoungeID = Convert.ToInt64(lstLoungeList.SelectedValue);
                LoungePatrons one = new LoungePatrons();
                one.BlackListed = (rbWhitelist.SelectedValue == "1");
                one.LoungeID = LoungeID;
                one.InvitedDate = DateTime.Now;
                one.RunID = 0;
                one.UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtAddPlayerPlayerID.Text.Trim(), out externalPlayerID);
                LoungeListDAL dal = new LoungeListDAL();
                long playerId = dal.FindPlayerID(one.UniversalPlayerID);
                if (playerId == 0)
                {
                    lblAddPlayerMessage.Text = Localize("PlayerNotFoundErrMsg"); 
                    return;
                }
                one.BlackListed = chkAddPlayerBlacklist.Checked;
                dal.AddLoungeInvitedPatron(0, LoungeID, one);
                btnWhiteListCount.Text = dal.GetInvitedPlayersCount(LoungeID, false).ToString();
                txtBrowserWhitelist.Text = btnWhiteListCount.Text;
                txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
                btnBlackListCount.Text = dal.GetInvitedPlayersCount(LoungeID, true).ToString();
                txtBrowserBlacklist.Text = btnBlackListCount.Text;
                txtFindPlayerBlacklist.Text = btnBlackListCount.Text;

                imgAddPlayer.Visible = true;
                imgAddPlayer.ImageUrl = "~/Images/Achiever/indicatorCheckBox.png";
                lblAddPlayerMessage.Text = Localize("PlayerAddedMsg");
                lblAddPlayerMessage.ForeColor = System.Drawing.Color.Green;
                btnAddPlayerSave.Visible = false;              
                txtAddPlayerPlayerID.Text = "";
                chkAddPlayerBlacklist.Checked = false;

            }
        }
        #endregion

        #region Find Player
        /// <summary>
        /// Handles the Click event of the btnFindPlayer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnFindPlayer_Click(object sender, EventArgs e)
        {
            txtFindPlayerPlayerID.Text = "";           
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Popup", "ShowFindPlayer();", true);            
            pnlwdwFindPlayer.Update();
        }
        /// <summary>
        /// Handles the Click event of the btnFindPlayerSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnFindPlayerSave_Click(object sender, EventArgs e)
        {
            if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtFindPlayerPlayerID, "Player ID", lblFindPlayerMessage)) return;
            if (lstLoungeList.SelectedItem != null)
            {
                long LoungeID = Convert.ToInt64(lstLoungeList.SelectedValue);
                string externalPlayerID = string.Empty;
                LoungeListDAL dal = new LoungeListDAL();
                wdgList.ClearDataSource();
                wdgList.DataSource = dal.ListPlayerInvitedEvents(Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtFindPlayerPlayerID.Text, out externalPlayerID), LoungeID, 100, 1);
                wdgList.DataBind();
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "Popup", "ShowFindPlayerList();", true);            
                UpwdwFindPlayerList.Update();
            }
        }
        /// <summary>
        /// Handles the Click event of the btnFindPlayerCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        
        /// <summary>
        /// Handles the Click event of the btnWhiteListCount control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnWhiteListCount_Click(object sender, EventArgs e)
        {
            if (lstLoungeList.SelectedItem != null)
            {
                Session["LoungeID"] = lstLoungeList.SelectedValue;
                Session["BlackList"] = false;
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "Popup", "ShowFindBrowseList();", true);
                UpwdwFindPlayerList.Update();
            }
        }
        /// <summary>
        /// Handles the Click event of the btnBlackListCount control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnBlackListCount_Click(object sender, EventArgs e)
        {
            if (lstLoungeList.SelectedItem != null)
            {
                Session["LoungeID"] = lstLoungeList.SelectedValue;
                Session["BlackList"] = true;
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "Popup", "ShowFindBrowseList();", true);
                UpwdwFindPlayerList.Update();
            }
        }
        #endregion

        /// <summary>
        /// Handles the Click event of the btnOverrideSchedule control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOverrideSchedule_Click(object sender, EventArgs e)
        {
            hidOverrideTab.Value = "Schedule";
            DisplayTab();
        }

        #endregion        

        #region " Bind/Validate BucketView Status & Permission "

        /// <summary>
        /// Bind/Validate BucketView Status & Permission.
        /// </summary>     
        public void BindBuckets()
        {
            try
            {
                List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> lstValidBucketViews = new List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo>();
                if (bucketViewInfo == null)
                {
                    List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                    if (extendedBucketViewList != null)
                    {
                        extendedBucketViewList = extendedBucketViewList.Where(x =>
                            x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                        lstValidBucketViews = bucketViewInfo = ValidateBucketViews(extendedBucketViewList);
                    }
                }
                else
                {
                    lstValidBucketViews = bucketViewInfo;
                }

                ddlBuckets.DataSource = lstValidBucketViews?.OrderBy(l => l.DisplayName);
                ddlBuckets.DataTextField = "DisplayName";
                ddlBuckets.DataValueField = "Id";
                ddlBuckets.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindBuckets", this.GetType().Name, ex.Message);
            }

        }

        private List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>();
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });
            var bucketViewsWithActiveBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();

            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            List<BucketViewInfo> lstBucketViewInfo = new List<BucketViewInfo>();
            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                if (!dictFreePlay.ContainsKey(x.Id))
                {
                    bool isFreeplay = info != null && info.IsFreeplay;
                    dictFreePlay.Add(x.Id, isFreeplay);
                }
                if (!dictAuthorisation.ContainsKey(x.Id))
                {
                    bool isFunctionAuth = info != null && info.IsFunctionalAuthorization;
                    dictAuthorisation.Add(x.Id, isFunctionAuth);
                }
                bool isFreeplayBucket = info != null && info.IsFreeplay;
                bool isTier = info != null && info.IsTierPoints;
                if (info != null && !info.IsFreeplay && !isTier)
                    lstBucketViewInfo.Add(x);

            });

            return lstBucketViewInfo.OrderBy(x => x.DisplayName).ToList();
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        #endregion

    }
}
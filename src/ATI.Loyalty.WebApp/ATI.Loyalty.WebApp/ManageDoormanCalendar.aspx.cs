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
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.WebApp.Common;
using System.Reflection;
using ATI.Loyalty.Common.Shared.Utilities;
using Ati.Buckets.Models.Messages;
using ATI.Loyalty.Common.Business.Utilities;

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
        private const string GroupBenefits = "tx.groupbenefits";

        private const string DEFAULT_CSSCLASS = "btn btn-sm btn-secondary btnWidth";
        private const string MODIFIED_CSSCLASS = "btn btn-sm btn-primary btnWidth";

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
        /// The list of group model benfit ids previously saved/stored in database for a lounge
        /// </summary>
        private List<GroupModel> _selectedGroupModels
        {
            get => (ViewState["SelectedGroupModels"] != null) ? (List<GroupModel>)ViewState["SelectedGroupModels"] : null;
            set => ViewState["SelectedGroupModels"] = value;
        }

        private List<GroupModel> GroupModelsForDoormanInDB
        {
            get => (ViewState["GroupModelsForDoormanInDB"] != null) ? (List<GroupModel>)ViewState["GroupModelsForDoormanInDB"] : null;
            set => ViewState["GroupModelsForDoormanInDB"] = value;
        }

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
              

                if (this.ValidatePageOnInitialization("MANAGEDOORMAN", "MANAGE DOORMAN CALENDAR", ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {

                    if (!Page.IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;
                        BindBuckets();
                        BindBucketName();

                        BindProperty();
                        BindRuleTier();

                        ddlLocation_SelectedIndexChanged(null, null);
                        ddlDoorman_SelectedIndexChanged(null, null);

                        if (ddlDoorman.SelectedIndex != -1)
                        {
                            BindMonth();
                        }
                        btnNormal_Click(null, null);
                        ddlLocation2_SelectedIndexChanged(null, null);
                        ddlLocationList_SelectedIndexChanged(null, null);
                        
                    }
                    lblMessage.Text = "";
                    lblMessage2.Text = "";
                    lblMessageList.Text = "";
                    lblMessageTier.Text = "";
                    txtFilter.Text = "";
                    txtFilterDoorman.Text = "";
                    txtFilterDoormanList.Text = "";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageDoormanCalendar", ex.Message);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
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
            pnlManageDoorman.Visible = false;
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
                    ddlDoorman.Visible = true;
                    lblSelectDoorman.Visible = true;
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
                    ddlDoorman.Visible = true;
                    lblSelectDoorman.Visible = true;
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
                    ddlDoorman.Visible = false;
                    lblSelectDoorman.Visible = false;
                    pnlBasic.Visible = false;
                    pnlRule.Visible = false;
                    pnlOverride.Visible = false;
                    pnlRight.Visible = false;
                    pnlManageDoorman.Visible = true;
                    setPermissions();
                    break;
                case "Tier":
                    pnlButtons.Visible = false;
                    pnlManageCost.Visible = true;
                    ddlDoorman.Visible = true;
                    lblSelectDoorman.Visible = true;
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
                    ddlDoorman.Visible = false;
                    lblSelectDoorman.Visible = false;
                    pnlBasic.Visible = false;
                    pnlRule.Visible = false;
                    pnlOverride.Visible = false;
                    pnlRight.Visible = false;
                    pnlManageList.Visible = true;
                    AddCssOfButtons();
                    setPermissions();
                    break;

            }
        }

        private void AddCssOfButtons()
        {
            //Adding default CSS
            if (lstDoormanList.SelectedIndex < 0 || !chkListBasedAccess.Checked)
            {
                btnWhiteListCount.AddCssClass(DEFAULT_CSSCLASS);
                btnBlackListCount.AddCssClass(DEFAULT_CSSCLASS);
                btnAddList.AddCssClass(DEFAULT_CSSCLASS);
                btnClearList.AddCssClass(DEFAULT_CSSCLASS);
                btnAddPlayer.AddCssClass(DEFAULT_CSSCLASS);
                btnFindPlayer.AddCssClass(DEFAULT_CSSCLASS);
                btnAddGroup.AddCssClass(DEFAULT_CSSCLASS);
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
            ddlDoorman_SelectedIndexChanged(null, null);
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
        /// Handles the Click event of the btnManageDoorman control.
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

            btnSaveDoorman.Visible = false;
            if (lstDoorman.SelectedItem != null)
            {
                if (lstDoorman.SelectedItem.Enabled == true)
                {
                    btnSaveDoorman.Visible = true;
                }
            }
        }
        /// <summary>
        /// Handles the Click event of the btnManageDoormanTier control.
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

            if (ddlDoorman.Items.Count == 0)
                pnlManageTier.Enabled = false;
            else
                pnlManageTier.Enabled = true;
        }
        /// <summary>
        /// Handles the Click event of the btnManageDoormanList control.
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
                long doormanId = Convert.ToInt64(ddlDoorman.SelectedValue == "" ? "0" : ddlDoorman.SelectedValue);
                List<UC_X_DoormanOverrideTierRule> twos = dal.GetDoormanOverrideTierRule(Convert.ToInt64(ddlRuleTier.SelectedValue), doormanId);
                month.highvolumelist = twos;
            }
            else
            {
                long scheduleId = 0;
                if (hidDoormanScheduleID != null && hidDoormanScheduleID.Value.ToString(CultureInfo.InvariantCulture) != string.Empty)
                {
                    scheduleId = Convert.ToInt64(hidDoormanScheduleID.Value);
                }

                List<ScheduleObject> ones = dal.GetDoormanSchedule(scheduleId, null);
                var one = new ScheduleObject();
                if (ones.Count > 0)
                {
                    one = ones[0];
                }

                month.SetSchedule(one);
                long doormanId = Convert.ToInt64(ddlDoorman.SelectedValue == "" ? "0" : ddlDoorman.SelectedValue);
                List<OverrideScheduleObject> twos = dal.GetDoormanOverrideSchedule(null, doormanId);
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
        /// Binds the doorman.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        private void BindDoorman(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> list = dal.GetDoormanList(null, PropertyID);
            ddlDoorman.DataSource = list;
            ddlDoorman.DataTextField = "Name";
            ddlDoorman.DataValueField = "ID";
            ddlDoorman.DataBind();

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
            hidDoormanScheduleID.Value = one.ScheduleID.ToString();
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
        private void BindOverrideTierRuleList(List<UC_X_DoormanOverrideTierRule> ones)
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
            hidDoormanOverrideScheduleID.Value = "";
            hidDoormanOverrideTierRuleID.Value = "";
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
        /// Resets the doorman.
        /// </summary>
        private void ResetDoorman()
        {
            hidDoormanID.Value = "";
            txtDoormanName.Text = "";
            txtDoormanDescription.Text = "";
            txtNonGamingCompPrice.Text = "";
            txtRevenueCenter.Text = "";
            lblMessage2.Text = "";
            btnDeleteDoorman.Visible = false;
            BindOutletList(Convert.ToInt64(ddlLocation.SelectedValue));
        }

        /// <summary>
        /// Resets the doorman list.
        /// </summary>
        private void ResetDoormanList()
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
                BindDoorman(Convert.ToInt64(ddlLocation.SelectedValue));

                if (ddlDoorman.Items.Count == 0)
                {
                    pnlManageTier.Enabled = false;
                    pnlTierDetail.Visible = false;
                    lstTier.SelectedIndex = -1;
                }
                else
                    pnlManageTier.Enabled = true;

                ddlDoorman_SelectedIndexChanged(null, null);

                ResetDoorman();
                BindManageDoorman(Convert.ToInt64(ddlLocation.SelectedValue));

                ResetDoormanList();
                BindManageDoormanList(Convert.ToInt64(ddlLocation.SelectedValue));

                if (hidDoormanScheduleID.Value != "")
                {
                    BindMonth();
                    btnNormal_Click(null, null);
                }
            }
        }
        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlDoorman control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlDoorman_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            if (ddlDoorman.SelectedValue == string.Empty)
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
                hidDoormanScheduleID.Value = string.Empty;
                month.SetSchedule(new ScheduleObject());
                displaymonth();
                btnSave.Enabled = false;
            }
            if (ddlDoorman.SelectedIndex != -1)
            {
                pnlTierDetail.Visible = false;
                lstTier.SelectedIndex = -1;

                DoormanDAL dal = new DoormanDAL(conn);
                {
                    List<DoormanObject> oneL = dal.GetDoormanList(Convert.ToInt64(ddlDoorman.SelectedValue), null);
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
                    DisplaySelectedDoormanSchedule();
                    List<OverrideScheduleObject> twos = dal.GetDoormanOverrideSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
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
                DisplaySelectedDoormanSchedule();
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
            List<UC_X_DoormanTierRule> ones = dal.GetDoormanTierRule(Convert.ToInt64(ddlRuleTier.SelectedValue), Convert.ToInt64(ddlDoorman.SelectedValue));
            if (ones == null || ones.Count == 0)
            {
                BindTierRule(new UC_X_DoormanTierRule());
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
            List<UC_X_DoormanOverrideTierRule> ones = dal.GetDoormanOverrideTierRule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
            BindOverrideTierRuleList(ones);
        }

        /// <summary>
        /// Binds the tier rule.
        /// </summary>
        /// <param name="one">The one.</param>
        private void BindTierRule(UC_X_DoormanTierRule one)
        {
            hidDoormanTierRuleID.Value = one.ID.ToString();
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
        private void BindOverrideTierRule(UC_X_DoormanOverrideTierRule one)
        {
            hidDoormanOverrideTierRuleID.Value = one.ID.ToString();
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
        /// Displays the selected doorman schedule.
        /// </summary>
        private void DisplaySelectedDoormanSchedule()
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<ScheduleObject> ones = dal.GetDoormanSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
            ScheduleObject one;
            if (ones == null || ones.Count == 0)
            {
                one = new ScheduleObject();
                one.ScheduleID = 0;
                one.DoormanID = Convert.ToInt64(ddlDoorman.SelectedValue);
                one.Name = ddlDoorman.SelectedItem.Text;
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
                one = dal.InsUpdDoormanSchedule(one);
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
                hidDoormanOverrideTierRuleID.Value = lstOverrideEvent.SelectedValue;
                DoormanDAL dal = new DoormanDAL(conn);
                List<UC_X_DoormanOverrideTierRule> ones = dal.GetDoormanOverrideTierRule(null, null, Convert.ToInt64(hidDoormanOverrideTierRuleID.Value));
                BindOverrideTierRule(ones[0]);
            }
            else
            {
                hidDoormanOverrideScheduleID.Value = lstOverrideEvent.SelectedValue;
                DoormanDAL dal = new DoormanDAL(conn);
                List<OverrideScheduleObject> ones = dal.GetDoormanOverrideSchedule(Convert.ToInt64(hidDoormanOverrideScheduleID.Value), null);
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
                UC_X_DoormanOverrideTierRule one = new UC_X_DoormanOverrideTierRule();
                one.ID = Convert.ToInt64(hidDoormanOverrideTierRuleID.Value);
                one.UpdatedBy = objSessionInfo.LoginName;
                if (dal.DelDoormanOverrideTierRule(one))
                {
                    List<UC_X_DoormanOverrideTierRule> twos = dal.GetDoormanOverrideTierRule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
                    BindOverrideTierRuleList(twos);
                    displaymonth();
                    lblMessage.Text = Localize("LblOverRideDelMsg");
                }
            }
            else
            {

                OverrideScheduleObject one = new OverrideScheduleObject();
                one.OverrideScheduleID = Convert.ToInt64(hidDoormanOverrideScheduleID.Value);
                one.UpdatedBy = objSessionInfo.LoginName;
                if (dal.DelDoormanOverrideSchedule(one))
                {
                    List<OverrideScheduleObject> twos = dal.GetDoormanOverrideSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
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
            List<UC_X_DoormanOverrideTierRule> twos = dal.GetDoormanOverrideTierRule(Convert.ToInt64(ddlRuleTierO.SelectedValue), Convert.ToInt64(ddlDoorman.SelectedValue));
            foreach (UC_X_DoormanOverrideTierRule two in twos)
            {
                if (tmpStart > tmpEnd)
                {
                    lblMessage.Text = Localize("TierRuleStFrmTmErrMsg");
                    return false;
                }
                if ((hidDoormanOverrideTierRuleID.Value == "") || (two.ID != Convert.ToInt64(hidDoormanOverrideTierRuleID.Value)))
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
            DoormanObject doorman = dal.GetDoormanList(Convert.ToInt64(ddlDoorman.SelectedValue), null).FirstOrDefault();
            hidAccessType.Value = doorman.AccessType;
            lblMessage.ForeColor = System.Drawing.Color.Red;
            if (rblAccessType.SelectedValue == "R")
            {
                if (hidAccessType.Value != "R")
                {
                    doorman.Active = true;
                    doorman.AccessType = "R";
                    doorman.UpdatedBy = objSessionInfo.LoginName;
                    dal.InsUpdDelDoorman(doorman);
                }
                if (hidActiveTab.Value == Localize("hdValueOveride"))
                {
                    if (ValidOverrideTierRule())
                    {
                        // Save Peak/OffPeak Value
                        UC_X_DoormanOverrideTierRule one = new UC_X_DoormanOverrideTierRule();
                        one.ID = hidDoormanOverrideTierRuleID.Value == "" ? 0 : Convert.ToInt64(hidDoormanOverrideTierRuleID.Value);
                        one.TierID = Convert.ToInt64(ddlRuleTierO.SelectedValue);
                        one.DoormanID = Convert.ToInt64(ddlDoorman.SelectedValue);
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
                        long oneID = dal.InsUpdDoormanOverrideTierRule(one);
                        List<UC_X_DoormanOverrideTierRule> twos = dal.GetDoormanOverrideTierRule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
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
                        UC_X_DoormanTierRule one = new UC_X_DoormanTierRule();
                        one.ID = hidDoormanTierRuleID.Value == "" ? 0 : Convert.ToInt64(hidDoormanTierRuleID.Value);
                        one.TierID = Convert.ToInt64(ddlRuleTier.SelectedValue);
                        one.DoormanID = Convert.ToInt64(ddlDoorman.SelectedValue);
                        one.EarnedPoints = Convert.ToDecimal(txtEarnedPoints.Text);
                        one.EarnedTripsCount = Convert.ToInt32(txtEarnedTripsCount.Text);
                        one.LostAmount = Convert.ToDecimal(txtLostAmount.Text);
                        one.LostInDays = Convert.ToInt32(txtLostInDays.Text);
                        one.DisplayPointsForTrips = Convert.ToInt32(txtDisplayPointsForTrips.Text);
                        one.Active = true;
                        one.UpdatedBy = objSessionInfo.LoginName;
                        long oneID = dal.InsUpdDoormanTierRule(one);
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
                    doorman.Active = true;
                    doorman.AccessType = "C";
                    doorman.UpdatedBy = objSessionInfo.LoginName;
                    dal.InsUpdDelDoorman(doorman);
                }
                if (pnlOverride.Visible)
                {

                    // Save Override Events
                    if (ValidOverrideSchedule())
                    {
                        OverrideScheduleObject one = new OverrideScheduleObject();
                        if (hidDoormanOverrideScheduleID.Value == "")
                        {
                            one.OverrideScheduleID = 0;
                        }
                        else
                        {
                            one.OverrideScheduleID = Convert.ToInt64(hidDoormanOverrideScheduleID.Value);
                        }
                        one.Name = txtEventName.Text;
                        one.Description = txtEventName.Text;
                        one.DoormanID = Convert.ToInt64(ddlDoorman.SelectedValue);
                        one.StartTime = Convert.ToDateTime(txtFrom.Text);
                        one.EndTime = Convert.ToDateTime(txtTo.Text);
                        one.Price = Convert.ToDecimal(txtCost.Text);
                        one.Active = true;
                        one.UpdatedBy = objSessionInfo.LoginName;
                        dal.InsUpdDoormanOverrideSchedule(one);
                        List<OverrideScheduleObject> twos = dal.GetDoormanOverrideSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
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
                        one.ScheduleID = Convert.ToInt64(hidDoormanScheduleID.Value);
                        one.DoormanID = Convert.ToInt64(ddlDoorman.SelectedValue);
                        one.Name = ddlDoorman.SelectedItem.Text;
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
                        one = dal.InsUpdDoormanSchedule(one);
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
            ddlDoorman_SelectedIndexChanged(null, null);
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
            List<OverrideScheduleObject> twos = dal.GetDoormanOverrideSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
            foreach (OverrideScheduleObject two in twos)
            {
                if (tmpStart > tmpEnd)
                {
                    lblMessage.Text = Localize("TierRuleStFrmTmErrMsg");
                    return false;
                }
                if ((hidDoormanOverrideScheduleID.Value == "") || (two.OverrideScheduleID != Convert.ToInt64(hidDoormanOverrideScheduleID.Value)))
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

        #region " Action for Manage Doormans"
        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlLocation2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlLocation2_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindManageDoorman(Convert.ToInt64(ddlLocation.SelectedValue));
            ResetDoorman();
        }
        /// <summary>
        /// Binds the manage doorman.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        private void BindManageDoorman(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> list = dal.GetDoormanList(null, PropertyID);
            lstDoorman.DataSource = list;
            lstDoorman.DataTextField = "Name";
            lstDoorman.DataValueField = "ID";
            lstDoorman.DataBind();
            lstDoorman1.DataSource = list;
            lstDoorman1.DataTextField = "Name";
            lstDoorman1.DataValueField = "ID";
            lstDoorman1.DataBind();
        }
        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstDoorman control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstDoorman_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidDoormanID.Value = lstDoorman.SelectedValue;
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> ones = dal.GetDoormanList(Convert.ToInt64(hidDoormanID.Value), null);
            txtDoormanName.Text = ones[0].Name;
            txtNonGamingCompPrice.Text = string.Format("{0}", ones[0].NonGamingCompPrice);
            txtRevenueCenter.Text = ones[0].RevenueCenter;
            txtDoormanDescription.Text = ones[0].Description;
            ddlOutletList.SelectedValue = activeOutlet(ones[0].OutletID) ? ones[0].OutletID.ToString() : "0";
            hidAccessType.Value = ones[0].AccessType;
            btnSaveDoorman.Visible = true;
            btnDeleteDoorman.Visible = true;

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
        /// Handles the Click event of the btnDeleteDoorman control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDeleteDoorman_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);

            DoormanObject one = new DoormanObject();
            one.ID = Convert.ToInt64(hidDoormanID.Value);
            one.Active = false;
            one.UpdatedBy = objSessionInfo.LoginName;
            dal.InsUpdDelDoorman(one);
            BindManageDoorman(Convert.ToInt64(ddlLocation.SelectedValue));
            BindDoorman(Convert.ToInt64(ddlLocation.SelectedValue));
            ddlDoorman_SelectedIndexChanged(null, null);
            ResetDoorman();
            lblMessage2.Text = Localize("DoormanDeletedMsg");
        }
        /// <summary>
        /// Handles the Click event of the btnSaveDoorman control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSaveDoorman_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            lblMessage2.ForeColor = System.Drawing.Color.Red;
            if (ValidDoorman())
            {
                DoormanObject one = new DoormanObject();
                if (hidDoormanID.Value == "")
                {
                    one.ID = 0;
                }
                else
                {
                    one.ID = Convert.ToInt64(hidDoormanID.Value);
                }
                one.Name = txtDoormanName.Text;
                one.Description = txtDoormanDescription.Text;
                one.NonGamingCompPrice = Convert.ToDecimal(txtNonGamingCompPrice.Text);
                one.RevenueCenter = txtRevenueCenter.Text;
                one.Active = true;
                one.PropertyID = Convert.ToInt64(ddlLocation.SelectedValue);
                one.UpdatedBy = objSessionInfo.LoginName;
                one.OutletID = ddlOutletList.SelectedValue == "0" ? 0 : Convert.ToInt64(ddlOutletList.SelectedValue);
                dal.InsUpdDelDoorman(one);
                BindManageDoorman(Convert.ToInt64(ddlLocation.SelectedValue));
                BindDoorman(Convert.ToInt64(ddlLocation.SelectedValue));
                ddlLocationList_SelectedIndexChanged(null, null);
                ddlDoorman_SelectedIndexChanged(null, null);
                ResetDoorman();
                DisplayTab();
                lblMessage2.Text = "Doorman Saved!";
                lblMessage2.ForeColor = System.Drawing.Color.Green;
            }
        }
        /// <summary>
        /// Handles the Click event of the btnAddDoorman control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddDoorman_Click(object sender, EventArgs e)
        {
            lstDoorman.SelectedIndex = -1;
            ResetDoorman();
            btnSaveDoorman.Visible = true;

        }
        /// <summary>
        /// Valids the doorman.
        /// </summary>
        /// <returns></returns>
        private bool ValidDoorman()
        {
            if (txtDoormanName.Text == "")
            {
                lblMessage2.Text = Localize("DoormanNameReqErrMsg");
                return false;
            }
            decimal tmp;
            if (!Decimal.TryParse(txtNonGamingCompPrice.Text, out tmp))
            {
                lblMessage2.Text = Localize("InvalidNonGamingCompPriceErrMSg");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Handles the Click event of the btnCancelDoorman control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelDoorman_Click(object sender, EventArgs e)
        {
            ddlLocation2_SelectedIndexChanged(null, null);
            btnSaveDoorman.Visible = false;
        }
        #endregion

        #region " Manage Doorman Tier"
        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            long tierID = Convert.ToInt64(lstTier.SelectedValue);
            long propertyID = Convert.ToInt64(ddlLocation.SelectedValue);
            long doormanID = Convert.ToInt64(ddlDoorman.SelectedValue);
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanTier> list = dal.GetDoormanTier(null, tierID, propertyID, doormanID);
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
                DoormanTier one = new DoormanTier();
                one.TierID = Convert.ToInt64(lstTier.SelectedValue);
                one.PropertyID = Convert.ToInt64(ddlLocation.SelectedValue);
                one.DoormanID = Convert.ToInt64(ddlDoorman.SelectedValue);
                one.FreeEntry = chkFreeEntry.Checked;
                one.EntriesPerDay = Convert.ToInt32(txtEntriesPerDay.Text);
                one.CompanionsPerDay = Convert.ToInt32(txtCompanionsPerDay.Text);
                one.UpdatedBy = objSessionInfo.LoginName;
                DoormanDAL dal = new DoormanDAL(conn);
                if (dal.UpdDoormanTier(one))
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

        #region " Manage Doorman White/Black List"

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
                BindManageDoormanList(Convert.ToInt64(ddlLocation.SelectedValue));
                ResetDoormanList();
                lstDoormanList_SelectedIndexChanged(null, null);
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
        /// Binds the manage doorman list.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        private void BindManageDoormanList(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> list = dal.GetDoormanList(null, PropertyID);
            lstDoormanList.DataSource = list;
            lstDoormanList.DataTextField = "Name";
            lstDoormanList.DataValueField = "ID";
            lstDoormanList.DataBind();
            lstDoormanList1.DataSource = list;
            lstDoormanList1.DataTextField = "Name";
            lstDoormanList1.DataValueField = "ID";
            lstDoormanList1.DataBind();
        }
        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstDoormanList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstDoormanList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDoormanList.SelectedItem != null)
            {
                long DoormanID = Convert.ToInt64(lstDoormanList.SelectedValue);
                DoormanListDAL dal = new DoormanListDAL();
                btnWhiteListCount.Text = dal.GetInvitedPlayersCount(DoormanID, false).ToString();
                txtBrowserWhitelist.Text = btnWhiteListCount.Text;
                txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
                btnBlackListCount.Text = dal.GetInvitedPlayersCount(DoormanID, true).ToString();
                txtBrowserBlacklist.Text = btnBlackListCount.Text;
                txtFindPlayerBlacklist.Text = btnBlackListCount.Text;
                ResetGroupSearchView();
                var selectedProperty = Convert.ToInt64(ddlLocation.SelectedValue);
                DoormanAccess one = dal.GetDoormanAccess(DoormanID, selectedProperty);
                chkListBasedAccess.Checked = one.ListBasedAccess;
                rblFreeEntryWithListAccess.SelectedValue = one.FreeEntryWithListAccess ? "1" : "0";
                chkListBasedAccess.Enabled = true;
                _selectedGroupModels = one?.GroupModels;
                GroupModelsForDoormanInDB = one?.GroupModels;
                SyncGroupModelDDL(_selectedGroupModels);
                chkListBasedAccess_CheckedChanged(null, null);
                btnSaveList.Visible = true;
                btnCancelList.Visible = true;
                ModifyCssOfButtons();
            }
            else
            {
                AddCssOfButtons();
                ResetDoormanList();
                chkListBasedAccess.Enabled = false;
                pnlWhiteList.Enabled = false;
                pnlListOrTier.Enabled = false;
                btnSaveList.Visible = false;
                btnCancelList.Visible = false;
                ddlGroups.ClearDataSource();
            }
        }

        private void ModifyCssOfButtons()
        {
            //Modifying CSS
            btnWhiteListCount.CssClass = btnWhiteListCount.CssClass.Replace(DEFAULT_CSSCLASS, MODIFIED_CSSCLASS);
            btnBlackListCount.CssClass = btnBlackListCount.CssClass.Replace(DEFAULT_CSSCLASS, MODIFIED_CSSCLASS);
            btnAddList.CssClass = btnAddList.CssClass.Replace(DEFAULT_CSSCLASS, MODIFIED_CSSCLASS);
            btnClearList.CssClass = btnClearList.CssClass.Replace(DEFAULT_CSSCLASS, MODIFIED_CSSCLASS);
            btnAddPlayer.CssClass = btnAddPlayer.CssClass.Replace(DEFAULT_CSSCLASS, MODIFIED_CSSCLASS);
            btnFindPlayer.CssClass = btnFindPlayer.CssClass.Replace(DEFAULT_CSSCLASS, MODIFIED_CSSCLASS);
            btnAddGroup.CssClass = btnAddGroup.CssClass.Replace(DEFAULT_CSSCLASS, MODIFIED_CSSCLASS);
        }

        private void ResetGroupSearchView()
        {
            uc_GroupSearchView.StartDate = string.Empty;
            uc_GroupSearchView.EndDate = string.Empty;
            uc_GroupSearchView.GroupMasterIds = new List<int>();
            uc_GroupSearchView.GroupName = string.Empty;
            uc_GroupSearchView.ContactName = string.Empty;
            uc_GroupSearchView.btnSearchResult_Click(null, null);
        }

        private void SyncGroupModelDDL(List<GroupModel> selectedGroupModels)
        {
            uc_GroupSearchView.SelectedGroups = new List<GroupModel>();
            var selectedMasterIDs = selectedGroupModels?.Select(x => x.GroupMasterID).ToList();
            uc_GroupSearchView.GroupMasterIds = selectedMasterIDs;
            uc_GroupSearchView.btnSearchResult_Click(null, null);
            UpdateGroupDDL();
        }

        private void UpdateGroupDDL()
        {
            ddlGroups.DataSource = _selectedGroupModels.Where(x => x.Active).ToList();
            ddlGroups.DisplayFieldName = "GroupName";
            ddlGroups.DataKeyName = "GroupMasterID";
            ddlGroups.DataBind();
        }

        /// <summary>
        /// Handles the Click event of the btnSaveList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSaveList_Click(object sender, EventArgs e)
        {
            lblMessageList.ForeColor = System.Drawing.Color.Red;
            if (lstDoormanList.SelectedItem != null)
            {
                long DoormanID = Convert.ToInt64(lstDoormanList.SelectedValue);
                DoormanListDAL dal = new DoormanListDAL();
                DoormanAccess one = new DoormanAccess();
                one.ID = DoormanID;
                one.ListBasedAccess = chkListBasedAccess.Checked;
                one.FreeEntryWithListAccess = rblFreeEntryWithListAccess.SelectedValue == "1";
                one.UpdatedBy = objSessionInfo.LoginName;
                dal.UpdateDoormanAccess(one);
                List<GroupMasterBenefits> masterBenefits = ApiHelper.RestApiAccess.GetMasterBenefits();
                var benfitID = masterBenefits?.FirstOrDefault(x => x.BenefitName.Equals("Doorman", StringComparison.InvariantCultureIgnoreCase))?.BenefitID;
                if (benfitID != null)
                {
                    GroupOptionBenefitRequest groupOptionBenefitRequest = new GroupOptionBenefitRequest();
                    groupOptionBenefitRequest.BenefitDateTime = DateTime.Now;
                    groupOptionBenefitRequest.GroupBenefits = new List<GroupBenefit>() { new GroupBenefit()
                    {
                        BenefitID = benfitID.Value,
                        OtherBenefitTypeID = DoormanID
                    }};
                    var userId = Convert.ToInt32(Session["LoginUserId"]);
                    List<GroupModel> selectedGroups = _selectedGroupModels.Where(x => x.Active).ToList();
                    dal.UpdateDoormanGroups(groupOptionBenefitRequest, selectedGroups, userId);

                    #region Assigning Removing Doorman Benefits from the player
                    var removedGroups = GroupModelsForDoormanInDB?.Where(p => !selectedGroups.Any(c => c.GroupMasterID == p.GroupMasterID)).ToList();
                    var addedGroups = selectedGroups?.Where(p => !GroupModelsForDoormanInDB.Any(c => c.GroupMasterID == p.GroupMasterID)).ToList();
                    DateTime currentDefaultPropertyDateTime = GetCurrentDefaultPropertyDateTime();
                    foreach (var group in removedGroups)
                    {
                        GroupBenefitsAssignRemove(currentDefaultPropertyDateTime, group.GroupMasterID, groupOptionBenefitRequest.GroupBenefits?.ToList(), true);
                    }
                    foreach (var group in addedGroups)
                    {
                        GroupBenefitsAssignRemove(currentDefaultPropertyDateTime, group.GroupMasterID, groupOptionBenefitRequest.GroupBenefits?.ToList());
                    }
                    GroupModelsForDoormanInDB = selectedGroups;
                    #endregion
                }
                lblMessageList.Text = Localize("DoormanAccessUpdateMsg");
                lblMessageList.ForeColor = System.Drawing.Color.Green;
            }
        }
        private DateTime GetCurrentDefaultPropertyDateTime()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);
            var currentPropertyDateTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propID);
            return currentPropertyDateTime;
        }
        private void GroupBenefitsAssignRemove(DateTime currentDate, int groupMasterId, List<GroupBenefit> groupBenefits, bool isRemove = false)
        {
            LoggingManager.WriteInfo($"Starting process for creating datatable for doorman benefits");
            DataTable dt = new DataTable();
            dt.Columns.Add("BenefitID", typeof(int));
            dt.Columns.Add("OtherBenefitTypeID", typeof(long));
            dt.Columns.Add("GroupMultiplier", typeof(decimal));
            foreach (var benefit in groupBenefits)
            {
                dt.Rows.Add(benefit.BenefitID, benefit.OtherBenefitTypeID, null);
            }
            LoggingManager.WriteInfo($"Finished process for creating doorman benefits");
            LoggingManager.WriteInfo($"Starting process for sending request for assign/remove of doorman benefits");
            GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
            benefitsAssignmentRequest.PropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
            benefitsAssignmentRequest.CurrentDate = currentDate;
            benefitsAssignmentRequest.UserID = (int)ApiHelper.SessionUserId;
            benefitsAssignmentRequest.GroupMasterID = groupMasterId;
            benefitsAssignmentRequest.RemoveGroupBenefits = isRemove;
            benefitsAssignmentRequest.BenefitsEntity = dt;
            ApiHelper.RestApiAccess.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);
            LoggingManager.WriteInfo("Finished process for sending request for assigning doorman benefits.");

        }
        /// <summary>
        /// Handles the Click event of the btnCancelList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelList_Click(object sender, EventArgs e)
        {
            lstDoormanList.SelectedIndex = -1;
            lstDoormanList_SelectedIndexChanged(null, null);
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
                ModifyCssOfButtons();
            }
            else
            {
                pnlListOrTier.Enabled = false;
                pnlWhiteList.Enabled = false;
                AddCssOfButtons();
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
                catch (Exception) { }

                if (dsFileContent != null && dsFileContent.Tables.Count > 0 && dsFileContent.Tables[0] != null && dsFileContent.Tables[0].Rows.Count > 0)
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
            if (lstDoormanList.SelectedItem != null)
            {
                long DoormanID = Convert.ToInt64(lstDoormanList.SelectedValue);
                string[] line = uploadfilecontent.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

                DoormanPatronsRun oneRun = new DoormanPatronsRun();
                oneRun.ListFile = FileUpload1.FileName;
                oneRun.DoormanID = DoormanID;
                oneRun.RunDate = DateTime.Now;
                oneRun.User = objSessionInfo.LoginName;

                DoormanListDAL dal = new DoormanListDAL();
                dal.BeginDoormanInvitedPatronsRun(oneRun);

                string externalPlayerID = string.Empty;
                foreach (string row in line)
                {
                    DoormanPatrons one = new DoormanPatrons();
                    one.BlackListed = (rbWhitelist.SelectedValue == "1");
                    one.DoormanID = oneRun.DoormanID;
                    one.InvitedDate = oneRun.RunDate;
                    one.RunID = oneRun.ID;
                    one.UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(row, out externalPlayerID);
                    dal.AddDoormanInvitedPatron(oneRun.ID, oneRun.DoormanID, one);
                }
                dal.CompleteDoormanInvitedPatronsRun(oneRun.ID);

                btnWhiteListCount.Text = dal.GetInvitedPlayersCount(DoormanID, false).ToString();
                txtBrowserWhitelist.Text = btnWhiteListCount.Text;
                txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
                btnBlackListCount.Text = dal.GetInvitedPlayersCount(DoormanID, true).ToString();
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
            if (lstDoormanList.SelectedItem != null)
            {
                long DoormanID = Convert.ToInt64(lstDoormanList.SelectedValue);

                DoormanListDAL dal = new DoormanListDAL();
                dal.ClearDoormanInvitedPatrons(DoormanID);
                btnWhiteListCount.Text = dal.GetInvitedPlayersCount(DoormanID, false).ToString();
                btnBlackListCount.Text = dal.GetInvitedPlayersCount(DoormanID, true).ToString();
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
            if (lstDoormanList.SelectedItem != null)
            {
                string externalPlayerID = string.Empty;
                long DoormanID = Convert.ToInt64(lstDoormanList.SelectedValue);
                DoormanPatrons one = new DoormanPatrons();
                one.BlackListed = (rbWhitelist.SelectedValue == "1");
                one.DoormanID = DoormanID;
                one.InvitedDate = DateTime.Now;
                one.RunID = 0;
                one.UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtAddPlayerPlayerID.Text.Trim(), out externalPlayerID);
                DoormanListDAL dal = new DoormanListDAL();
                long playerId = dal.FindPlayerID(one.UniversalPlayerID);
                if (playerId == 0)
                {
                    lblAddPlayerMessage.Text = Localize("PlayerNotFoundErrMsg");
                    return;
                }
                one.BlackListed = chkAddPlayerBlacklist.Checked;
                dal.AddDoormanInvitedPatron(0, DoormanID, one);
                btnWhiteListCount.Text = dal.GetInvitedPlayersCount(DoormanID, false).ToString();
                txtBrowserWhitelist.Text = btnWhiteListCount.Text;
                txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
                btnBlackListCount.Text = dal.GetInvitedPlayersCount(DoormanID, true).ToString();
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
            if (lstDoormanList.SelectedItem != null)
            {
                long DoormanID = Convert.ToInt64(lstDoormanList.SelectedValue);
                string externalPlayerID = string.Empty;
                DoormanListDAL dal = new DoormanListDAL();
                wdgList.ClearDataSource();
                wdgList.DataSource = dal.ListPlayerInvitedEvents(Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtFindPlayerPlayerID.Text, out externalPlayerID), DoormanID, 100, 1);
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
            if (lstDoormanList.SelectedItem != null)
            {
                Session["DoormanID"] = lstDoormanList.SelectedValue;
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
            if (lstDoormanList.SelectedItem != null)
            {
                Session["DoormanID"] = lstDoormanList.SelectedValue;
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

        protected void btnAddGroup_Click(object sender, EventArgs e)
        {
            ddlLocation.CssClass = ddlLocation.CssClass.Replace("searchable", "replaceable");
            uc_GroupSearchView.ResetGridPageIndex();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchGroupSearchPopup", "LaunchGroupSearchPopup('Add/Remove Groups');", true);
        }

        protected void btnCancelGroupPopup_Click(object sender, EventArgs e)
        {
            ddlLocation.CssClass = ddlLocation.CssClass.Replace("replaceable", "searchable");
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divGroupSearchPopup');", true);
        }

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            ddlLocation.CssClass = ddlLocation.CssClass.Replace("replaceable", "searchable");
            _selectedGroupModels = uc_GroupSearchView.SelectedGroups.Where(x => x.Active).DistinctBy(x => x.GroupMasterID).ToList();
            uc_GroupSearchView.GroupMasterIds = _selectedGroupModels.Select(x => x.GroupMasterID).ToList();
            uc_GroupSearchView.btnSearchResult_Click(null, null);
            UpdateGroupDDL();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divDiscountCriteriaPopup');", true);
        }
        protected void uc_CustomDataList_Deleting(object sender, EventArgs e)
        {
            try
            {
                DataListItem data = (DataListItem)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnDataKeyValue = (HiddenField)data.FindControl("hdnDataKeyValue");
                int.TryParse(hdnDataKeyValue.Value, out var groupId);
                uc_GroupSearchView.GroupMasterIds.Remove(groupId);
                uc_GroupSearchView.btnSearchResult_Click(null, null);
                _selectedGroupModels.RemoveAll(x => x.GroupMasterID.Equals(groupId));
                UpdateGroupDDL();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
    }
}
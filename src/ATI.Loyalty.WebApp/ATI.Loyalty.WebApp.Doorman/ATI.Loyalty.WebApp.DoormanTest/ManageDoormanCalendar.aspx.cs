using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Sql;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Doorman.DAL;
using ATI.Loyalty.Doorman.Data;
using DoormanTest;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Doorman.Common;

namespace ATI.Loyalty.WebApp
{

    public partial class ManageDoormanCalendar : System.Web.UI.Page
    {
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;


        SqlDbConnectFactory conn;
        htmlMonth month = new htmlMonth();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string loungecnn = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
                conn = new SqlDbConnectFactory(loungecnn);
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
                ErrorLoggerDAL.ErrorLog("Page_Load", "Manage Lounge Calendar", ex.Message);
            }
        }

        /// <summary>
        /// Binds the name of the bucket.
        /// </summary>
        private void BindBucketName()
        {
            ConfigInfo objConfig = ConfigDetailsDAL.Get("DOORMAN_CONFIG");
            List<ConfigDetailValues> list = ConfigDetailsDAL.GetConfigDetailsListById(objConfig.DOORMAN_CONFIG_ID);
            ConfigDetailValues one = list.Find(x => x.ConfigValue1.ToUpper() == "BUCKET");
            if (one != null)
            {
                string bucketname = string.Empty;
                switch (one.ConfigValue3)
                {
                    case "1":
                        bucketname = Global.DisplayName.DisplayNameTierPoints;
                        break;
                    case "2":
                        bucketname = Global.DisplayName.DisplayNameCashbackPoints;
                        break;
                    case "3":
                        bucketname = Global.DisplayName.DisplayNameComps;
                        break;
                    case "4":
                        bucketname = Global.DisplayName.DisplayNameTierPoints;
                        break;
                    case "6":
                        bucketname = Global.DisplayName.DisplayNameGiftPoints;
                        break;
                }
                lblOffPeak.Text = string.Format("Non-Peak {0} Cost", bucketname);
                lblPeak.Text = string.Format("Peak {0} Cost<br/>by Day of Week", bucketname);
            }
        }

        #region Tab Menu Event
        private void ResetTab()
        {
            btnNormal.RemoveCssClass("bg-color");
            btnManageLounge.RemoveCssClass("bg-color");
            btnOverride.RemoveCssClass("bg-color");
            btnManageLoungeTier.RemoveCssClass("bg-color");
            btnManageLoungeList.RemoveCssClass("bg-color");
            pnlManageCost.Visible = false;
            pnlManageLounge.Visible = false;
            pnlManageTier.Visible = false;
            pnlManageList.Visible = false;
        }
        private void DisplayTab()
        {
            if (rblAccessType.SelectedValue == "R")
            {
                btnNormal.Text = "Manage Lounge Access Rule";
                btnOverride.Text = "Manage High Volumn Period";
                btnOverrideDetail.Text = "Rule";
            }
            else
            {
                btnNormal.Text = "Manage Lounge Access Cost";
                btnOverride.Text = "Manage Override Cost";
                btnOverrideDetail.Text = "Cost";
            }
            switch (hidActiveTab.Value)
            {
                case "Schedule":
                    pnlManageCost.Visible = true;
                    pnlOverride.Visible = false;
                    pnlBasic.Visible = true;
                    if (rblAccessType.SelectedValue == "R")
                    {
                        pnlRule.Visible = true;
                        pnlNormal.Visible = false;
                    }
                    else
                    {
                        pnlRule.Visible = false;
                        pnlNormal.Visible = true;
                    }
                    setPermissions();
                    break;
                case "Override":
                    pnlManageCost.Visible = true;
                    pnlOverride.Visible = Visible;
                    pnlBasic.Visible = false;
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
                case "Lounge":
                    pnlManageLounge.Visible = true;
                    setPermissions();
                    break;
                case "Tier":
                    pnlManageTier.Visible = true;
                    setPermissions();
                    break;
                case "LoungeList":
                    pnlManageList.Visible = true;
                    setPermissions();
                    break;

            }
        }

        protected void btnOverride_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Lounge Calendar Control - Override Cost";
            ResetTab();
            btnOverride.AddCssClass("bg-color");
            hidActiveTab.Value = "Override";
            DisplayTab();
        }
        protected void btnNormal_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Lounge Calendar Control - Manage Peak and Non-Peak Cost";
            ResetTab();
            btnNormal.AddCssClass("bg-color");
            hidActiveTab.Value = "Schedule";
            DisplayTab();
        }


        protected void btnManageLounge_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Lounge Calendar Control - Manage Lounge";
            ResetTab();
            btnManageLounge.AddCssClass("bg-color");
            hidActiveTab.Value = "Lounge";
            DisplayTab();
        }
        protected void btnManageLoungeTier_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Lounge Calendar Control - Manage Tier";
            ResetTab();
            btnManageLoungeTier.AddCssClass("bg-color");
            BindTier();
            btnCancelTier_Click(null, null);
            hidActiveTab.Value = "Tier";
            DisplayTab();
        }
        protected void btnManageLoungeList_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Lounge Calendar Control - Manage White List";
            ResetTab();
            btnManageLoungeList.AddCssClass("bg-color");
            hidActiveTab.Value = "LoungeList";
            DisplayTab();
        }
        #endregion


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
                List<ScheduleObject> ones = dal.GetLoungeSchedule(Convert.ToInt64(value: hidLoungeScheduleID == null || hidLoungeScheduleID.Value.ToString(CultureInfo.InvariantCulture) == string.Empty ? "0" : hidLoungeScheduleID.Value), null);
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

        #region Data for Cost and Override

        private void BindMonth()
        {
            displaymonth();
        }

        private void BindProperty()
        {
            DoormanDAL dal = new DoormanDAL(conn);
            string adsgroup = Session["ADGroupList"] as string;
            List<LocationObject> list = dal.GetLocationList(adsgroup);
            ddlLocation.DataSource = list;
            ddlLocation.DataTextField = "PropertyName";
            ddlLocation.DataValueField = "PropertyID";
            ddlLocation.DataBind();

            ddlLocation2.DataSource = list;
            ddlLocation2.DataTextField = "PropertyName";
            ddlLocation2.DataValueField = "PropertyID";
            ddlLocation2.DataBind();

            ddlLocationList.DataSource = list;
            ddlLocationList.DataTextField = "PropertyName";
            ddlLocationList.DataValueField = "PropertyID";
            ddlLocationList.DataBind();
        }


        private void BindLounge(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> list = dal.GetLoungeList(null, PropertyID);
            ddlLounge.DataSource = list;
            ddlLounge.DataTextField = "Name";
            ddlLounge.DataValueField = "ID";
            ddlLounge.DataBind();
        }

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
            displaymonth();
        }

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

            btnDeleteEvent.Visible = false;
        }

        private void ResetLounge()
        {
            hidLoungeID.Value = "";
            txtLoungeName.Text = "";
            txtLoungeDescription.Text = "";
            txtNonGamingCompPrice.Text = "";
            txtRevenueCenter.Text = "";
            lblMessage2.Text = "";
            btnDeleteLounge.Visible = false;
            BindOutletList(Convert.ToInt64(ddlLocation2.SelectedValue));
        }

        private void ResetLoungeList()
        {
            chkListBasedAccess.Checked = false;
            rblFreeEntryWithListAccess.SelectedValue = "0";
            btnWhiteListCount.Text = "";
            btnBlackListCount.Text = "";
            pnlWhiteList.Enabled = false;
        }
        #endregion

        #region Action for Cost and Override
        protected void btnNext_Click(object sender, EventArgs e)
        {
            hidCurrentMonth.Value = Convert.ToDateTime(hidCurrentMonth.Value).AddMonths(1).ToString();
            displaymonth();
        }
        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            hidCurrentMonth.Value = Convert.ToDateTime(hidCurrentMonth.Value).AddMonths(-1).ToString();
            displaymonth();

        }

        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLocation.SelectedIndex != -1)
            {
                BindLounge(Convert.ToInt64(ddlLocation.SelectedValue));
                ddlLounge_SelectedIndexChanged(null, null);
                if (hidLoungeScheduleID.Value != "")
                {
                    BindMonth();
                    btnNormal_Click(null, null);
                }
            }
        }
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
                DoormanDAL dal = new DoormanDAL(conn);
                {
                    List<DoormanObject> oneL = dal.GetLoungeList(Convert.ToInt64(ddlLounge.SelectedValue), null);
                    hidAccessType.Value = oneL[0].AccessType;
                    rblAccessType.SelectedValue = hidAccessType.Value == "R" ? "R" : "C";
                }

                if (hidAccessType.Value == "R")
                {
                    ddlRuleTier_SelectedIndexChanged(null, null);
                    DisplaySelectedOverrideTierRule();
                }
                else
                {
                    DisplaySelectedLoungeSchedule();
                    List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
                    BindOverrideSchedule(twos);
                    pnlRight.Visible = true;
                }


                DisplayTab();
            }
        }

        protected void rblAccessType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblAccessType.SelectedValue == "R")
            {
                DisplaySelectedTierRule();
                DisplaySelectedOverrideTierRule();
            }
            else
                DisplaySelectedLoungeSchedule();
            DisplayTab();
        }

        protected void ddlRuleTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplaySelectedTierRule();
            displaymonth();
        }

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
        private void DisplaySelectedOverrideTierRule()
        {
            DoormanDAL dal = new DoormanDAL(conn);

            List<UC_X_LoungeOverrideTierRule> ones = dal.GetLoungeOverrideTierRule(null, Convert.ToInt64(ddlLounge.SelectedValue));
            BindOverrideTierRuleList(ones);
        }

        private void BindTierRule(UC_X_LoungeTierRule one)
        {
            hidLoungeTierRuleID.Value = one.ID.ToString();
            txtEarnedPoints.Text = string.Format("{0:N0}", one.EarnedPoints);
            txtEarnedTripsCount.Text = string.Format("{0:N0}", one.EarnedTripsCount);
            txtLostAmount.Text = string.Format("{0:N0}", one.LostAmount);
            txtLostInDays.Text = string.Format("{0:N0}", one.LostInDays);
            txtDisplayPointsForTrips.Text = string.Format("{0:N0}", one.DisplayPointsForTrips);
        }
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
        }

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

        protected void btnAddEvent_Click(object sender, EventArgs e)
        {
            lstOverrideEvent.SelectedIndex = -1;
            ResetOverride();
        }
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
                    lblMessage.Text = "Override Rule Deleted";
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
                    lblMessage.Text = "Override Event Deleted";
                }
            }

        }
        private bool ValidOverrideTierRule()
        {
            if (txtEventName.Text == "")
            {
                lblMessage.Text = "Event Name is required";
                return false;
            }
            decimal tmp;
            if (!Decimal.TryParse(txtCost.Text, out tmp))
            {
                lblMessage.Text = "Invalid Override Cost";
                return false;
            }
            DateTime tmpStart;
            if (!DateTime.TryParse(txtFrom.Text, out tmpStart))
            {
                lblMessage.Text = "Invalid Start Date";
                return false;
            }
            DateTime tmpEnd;
            if (!DateTime.TryParse(txtTo.Text, out tmpEnd))
            {
                lblMessage.Text = "Invalid End Date";
                return false;
            }

            DoormanDAL dal = new DoormanDAL(conn);
            List<UC_X_LoungeOverrideTierRule> twos = dal.GetLoungeOverrideTierRule(Convert.ToInt64(ddlRuleTierO.SelectedValue) , Convert.ToInt64(ddlLounge.SelectedValue));
            foreach (UC_X_LoungeOverrideTierRule two in twos)
            {
                if (tmpStart > tmpEnd)
                {
                    lblMessage.Text = "From Time cannot be after To Time";
                    return false;
                }
                if ((hidLoungeOverrideTierRuleID.Value == "") || (two.ID != Convert.ToInt64(hidLoungeOverrideTierRuleID.Value)))
                {
                    if (tmpStart.Date <= two.StartTime.Date && tmpEnd.Date >= two.StartTime.Date)
                    {
                        lblMessage.Text = string.Format("Override conflict with {0}", two.Name);
                        return false;
                    }
                    if (two.StartTime.Date <= tmpStart.Date && two.EndTime.Date >= tmpStart.Date)
                    {
                        lblMessage.Text = string.Format("Override conflict with {0}", two.Name);
                        return false;
                    }
                }
            }
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtEarnedPointsO, "Earned Points", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtEarnedTripsCountO, "Trips Count", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtLostAmountO, "Lose N Dollar", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtLostInDaysO, "Single Trip in Days", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtDisplayPointsForTripsO, "Display Points For Trips", lblMessage)) return false;
            return true;
        }
        private bool ValidTierRule()
        {
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtEarnedPoints, "Earned Points", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtEarnedTripsCount, "Trips Count", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtLostAmount, "Lose N Dollar", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtLostInDays, "Single Trip in Days", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtDisplayPointsForTrips, "Display Points For Trips", lblMessage)) return false;
            return true;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);

            if (rblAccessType.SelectedValue == "R")
            {
                if (hidAccessType.Value != "R")
                {
                    DoormanObject one = new DoormanObject() { ID = Convert.ToInt64(ddlLounge.SelectedValue), Active = true, AccessType = "R", UpdatedBy = objSessionInfo.LoginName };
                    dal.InsUpdDelLounge(one);
                }
                if (hidActiveTab.Value == "Override")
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
                        one.Active = true;
                        one.UpdatedBy = objSessionInfo.LoginName;
                        long oneID = dal.InsUpdLoungeOverrideTierRule(one);
                        List<UC_X_LoungeOverrideTierRule> twos = dal.GetLoungeOverrideTierRule(null, Convert.ToInt64(ddlLounge.SelectedValue));
                        BindOverrideTierRuleList(twos);
                        displaymonth();
                        lblMessage.Text = "Override Rule Saved!";
                    }
                }
                else
                {
                    if (ValidTierRule())
                    {
                        // Save Peak/OffPeak Value

                        UC_X_LoungeTierRule one = new UC_X_LoungeTierRule();
                        one.ID = hidLoungeTierRuleID.Value==""?0:Convert.ToInt64(hidLoungeTierRuleID.Value);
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
                        lblMessage.Text = "Access Rule Saved!";
                    }
                }
            }
            else
            {
                if (hidAccessType.Value == "R")
                {
                    DoormanObject one = new DoormanObject() { ID = Convert.ToInt64(ddlLounge.SelectedValue), Active = true, AccessType = "C", UpdatedBy = objSessionInfo.LoginName };
                    dal.InsUpdDelLounge(one);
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
                        lblMessage.Text = "Override Event Saved!";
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
                        dal.InsUpdLoungeSchedule(one);
                        displaymonth();
                        lblMessage.Text = "Peak and Non-Peak Cost Saved!";
                    }
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ddlLounge_SelectedIndexChanged(null, null);
        }

        private bool ValidSchedule()
        {
            decimal tmp;
            if (!Decimal.TryParse(txtPeak.Text, out tmp))
            {
                lblMessage.Text = "Invalid Peak Price";
                return false;
            }
            if (!Decimal.TryParse(txtOffPeak.Text, out tmp))
            {
                lblMessage.Text = "Invalid Off Peak Price";
                return false;
            }
            return true;
        }
        private bool ValidOverrideSchedule()
        {
            if (txtEventName.Text == "")
            {
                lblMessage.Text = "Event Name is required";
                return false;
            }
            decimal tmp;
            if (!Decimal.TryParse(txtCost.Text, out tmp))
            {
                lblMessage.Text = "Invalid Override Cost";
                return false;
            }
            DateTime tmpStart;
            if (!DateTime.TryParse(txtFrom.Text, out tmpStart))
            {
                lblMessage.Text = "Invalid Start Date";
                return false;
            }
            DateTime tmpEnd;
            if (!DateTime.TryParse(txtTo.Text, out tmpEnd))
            {
                lblMessage.Text = "Invalid End Date";
                return false;
            }

            DoormanDAL dal = new DoormanDAL(conn);
            List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
            foreach (OverrideScheduleObject two in twos)
            {
                if (tmpStart > tmpEnd)
                {
                    lblMessage.Text = "From Time cannot be after To Time";
                    return false;
                }
                if ((hidLoungeOverrideScheduleID.Value == "") || (two.OverrideScheduleID != Convert.ToInt64(hidLoungeOverrideScheduleID.Value)))
                {
                    if (tmpStart.Date <= two.StartTime.Date && tmpEnd.Date >= two.StartTime.Date)
                    {
                        lblMessage.Text = string.Format("Override conflict with {0}", two.Name);
                        return false;
                    }
                    if (two.StartTime.Date <= tmpStart.Date && two.EndTime.Date >= tmpStart.Date)
                    {
                        lblMessage.Text = string.Format("Override conflict with {0}", two.Name);
                        return false;
                    }
                }
            }

            return true;
        }
        #endregion

        #region SET PERMISSIONS

        private void setPermissions()
        {
            btnManageLounge.Visible = objGroupPermission.EDITLOUNGES;
            btnManageLoungeTier.Visible = objGroupPermission.EDITLOUNGETIER;
            btnManageLoungeList.Visible = objGroupPermission.EDITLOUNGELIST;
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
                
        #region Action for Manage Lounges
        protected void ddlLocation2_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindManageLounge(Convert.ToInt64(ddlLocation2.SelectedValue));
            ResetLounge();
        }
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

            btnDeleteLounge.Visible = true;

        }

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
        protected void btnDeleteLounge_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);

            DoormanObject one = new DoormanObject();
            one.ID = Convert.ToInt64(hidLoungeID.Value);
            one.Active = false;
            one.UpdatedBy = objSessionInfo.LoginName;
            dal.InsUpdDelLounge(one);
            BindManageLounge(Convert.ToInt64(ddlLocation2.SelectedValue));
            BindLounge(Convert.ToInt64(ddlLocation.SelectedValue));
            ddlLounge_SelectedIndexChanged(null, null);
            ResetLounge();
            lblMessage2.Text = "Lounge Deleted!";
        }
        protected void btnSaveLounge_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);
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
                one.PropertyID = Convert.ToInt64(ddlLocation2.SelectedValue);
                one.UpdatedBy = objSessionInfo.LoginName;
                one.OutletID = ddlOutletList.SelectedValue == "0" ? 0 : Convert.ToInt64(ddlOutletList.SelectedValue);
                dal.InsUpdDelLounge(one);
                BindManageLounge(Convert.ToInt64(ddlLocation2.SelectedValue));
                BindLounge(Convert.ToInt64(ddlLocation.SelectedValue));
                ddlLocationList_SelectedIndexChanged(null, null);
                ddlLounge_SelectedIndexChanged(null, null);
                ResetLounge();
                DisplayTab();
                lblMessage2.Text = "Lounge Saved!";
            }
        }
        protected void btnAddLounge_Click(object sender, EventArgs e)
        {
            lstLounge.SelectedIndex = -1;
            ResetLounge();

        }
        private bool ValidLounge()
        {
            if (txtLoungeName.Text == "")
            {
                lblMessage2.Text = "Lounge Name is required";
                return false;
            }
            decimal tmp;
            if (!Decimal.TryParse(txtNonGamingCompPrice.Text, out tmp))
            {
                lblMessage2.Text = "Invalid Non Gaming Comp Price";
                return false;
            }
            return true;
        }

        protected void btnCancelLounge_Click(object sender, EventArgs e)
        {
            ddlLocation2_SelectedIndexChanged(null, null);
        }
        #endregion

        #region Manage Lounge Tier
        protected void lstTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            long tierID = Convert.ToInt64(lstTier.SelectedValue);
            DoormanDAL dal = new DoormanDAL(conn);
            List<LoungeTier> list = dal.GetLoungeTier(null, tierID, null, null);
            if (list == null || list.Count == 0)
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
        private bool ValidTier()
        {
            if (txtEntriesPerDay.Text.Trim() == "0") return true;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtEntriesPerDay, "Guests per Day", lblMessageTier)) return false;
            if (txtCompanionsPerDay.Text.Trim() == "0") return true;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtCompanionsPerDay, "Companion Guests per Day", lblMessageTier)) return false;
            return true;
        }
        protected void btnSaveTier_Click(object sender, EventArgs e)
        {
            if (ValidTier())
            {
                LoungeTier one = new LoungeTier();
                one.TierID = Convert.ToInt64(lstTier.SelectedValue);
                one.FreeEntry = chkFreeEntry.Checked;
                one.EntriesPerDay = Convert.ToInt32(txtEntriesPerDay.Text);
                one.CompanionsPerDay = Convert.ToInt32(txtCompanionsPerDay.Text);
                one.UpdatedBy = objSessionInfo.LoginName;
                DoormanDAL dal = new DoormanDAL(conn);
                if (dal.UpdLoungeTier(one))
                {
                    lblMessageTier.Text = "Tier Saved!";
                }
                else
                {
                    lblMessageTier.Text = "Tier Saving Error!";
                }
            }
        }
        protected void btnCancelTier_Click(object sender, EventArgs e)
        {
            pnlTierDetail.Visible = false;
            lstTier.SelectedIndex = -1;
        }
        private void BindTier()
        {
            ExDAL dal = new ExDAL(conn);
            var list = dal.GetTierList();
            lstTier.DataSource = list;
            lstTier.DataTextField = "TierName";
            lstTier.DataValueField = "TierID";
            lstTier.DataBind();
        }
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

        #region Manage Lounge White/Black List

        #region Display
        protected void ddlLocationList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLocationList.SelectedIndex != -1)
            {
                BindManageLoungeList(Convert.ToInt64(ddlLocationList.SelectedValue));
                ResetLoungeList();
                lstLoungeList_SelectedIndexChanged(null, null);
            }
        }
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
        protected void btnSaveList_Click(object sender, EventArgs e)
        {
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
                lblMessageList.Text = "Lounge Access Updated";
            }
        }
        protected void btnCancelList_Click(object sender, EventArgs e)
        {
            lstLoungeList.SelectedIndex = -1;
            lstLoungeList_SelectedIndexChanged(null, null);
        }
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
        protected void btnUploadAdd_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                System.IO.Stream myStream;
                Int32 fileLen;
                StringBuilder displayString = new StringBuilder();
                // Get the length of the file.
                fileLen = FileUpload1.PostedFile.ContentLength;
                // Create a byte array to hold the contents of the file.
                Byte[] Input = new Byte[fileLen];
                // Initialize the stream to read the uploaded file.
                myStream = FileUpload1.FileContent;
                // Read the file into the byte array.
                myStream.Read(Input, 0, fileLen);
                // Copy the byte array to a string.
                for (int loop1 = 0; loop1 < fileLen; loop1++)
                {
                    displayString.Append(Convert.ToChar(Input[loop1]).ToString());
                }
                ProcessingUploadedFile(displayString.ToString());
                wdwUpload.Visible = false;
            }
        }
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
        protected void btnAddList_Click(object sender, EventArgs e)
        {
            FileUpload1.Attributes.Clear();
            wdwUpload.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            wdwUpload.Visible = true;
        }
        protected void btnUploadCancel_Click(object sender, EventArgs e)
        {
            wdwUpload.Visible = false;
        }
        #endregion

        #region Clear List
        protected void btnClearCancel_Click(object sender, EventArgs e)
        {
            wdwClear.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            wdwClear.Visible = false;
        }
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
                wdwClear.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                wdwClear.Visible = false;
            }
        }
        protected void btnClearList_Click(object sender, EventArgs e)
        {
            wdwClear.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            wdwClear.Visible = true;
        }
        #endregion

        #region Add Player
        protected void btnAddPlayerCancel_Click(object sender, EventArgs e)
        {
            wdwAddPlayer.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            wdwAddPlayer.Visible = false;
        }
        protected void btnAddPlayer_Click(object sender, EventArgs e)
        {
            txtAddPlayerPlayerID.Text = "";
            imgAddPlayer.Visible = false;
            btnAddPlayerSave.Visible = true;
            lblAddPlayerMessage.Text = "";
            wdwAddPlayer.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            wdwAddPlayer.Visible = true;
        }
        protected void btnAddPlayerSave_Click(object sender, EventArgs e)
        {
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
                one.UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtAddPlayerPlayerID.Text, out externalPlayerID);
                LoungeListDAL dal = new LoungeListDAL();
                long playerId = dal.FindPlayerID(one.UniversalPlayerID);
                if (playerId == 0)
                {
                    lblAddPlayerMessage.Text = "Player Not Found";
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
                lblAddPlayerMessage.Text = "";
                btnAddPlayerSave.Visible = false;
            }
        }
        #endregion

        #region Find Player
        protected void btnFindPlayer_Click(object sender, EventArgs e)
        {
            txtFindPlayerPlayerID.Text = "";
            wdwFindPlayer.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            wdwFindPlayer.Visible = true;
        }
        protected void btnFindPlayerSave_Click(object sender, EventArgs e)
        {
            if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtFindPlayerPlayerID, "Player ID", lblFindPlayerMessage)) return;
            if (lstLoungeList.SelectedItem != null)
            {
                long LoungeID = Convert.ToInt64(lstLoungeList.SelectedValue);
                string externalPlayerID = string.Empty;
                LoungeListDAL dal = new LoungeListDAL();
                wdgList.ClearDataSource();
                wdgList.DataSource = dal.ListPlayerInvitedEvents(Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtFindPlayerPlayerID.Text,out externalPlayerID), LoungeID, 100, 1);
                wdgList.DataBind();
                wdwFindPlayerList.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                wdwFindPlayerList.Visible = true;
            }
        }
        protected void btnFindPlayerCancel_Click(object sender, EventArgs e)
        {
            wdwFindPlayer.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            wdwFindPlayer.Visible = false;

        }
        protected void btnWhiteListCount_Click(object sender, EventArgs e)
        {
            if (lstLoungeList.SelectedItem != null)
            {
                Session["LoungeID"] = lstLoungeList.SelectedValue;
                Session["BlackList"] = false;
                wdwBrowserList.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                wdwBrowserList.Visible = true;
            }
        }
        protected void btnBlackListCount_Click(object sender, EventArgs e)
        {
            if (lstLoungeList.SelectedItem != null)
            {
                Session["LoungeID"] = lstLoungeList.SelectedValue;
                Session["BlackList"] = true;
                wdwBrowserList.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                wdwBrowserList.Visible = true;
            }
        }
        #endregion

        protected void btnOverrideSchedule_Click(object sender, EventArgs e)
        {
            hidOverrideTab.Value = "Schedule";
            DisplayTab();
        }






        #endregion

        protected void btnOverrideDetail_Click(object sender, EventArgs e)
        {
            hidOverrideTab.Value = "Detail";
            DisplayTab();
        }



    }
}
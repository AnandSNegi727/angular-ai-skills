using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Rewards.Data.Achiever;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Doorman.Common;
using System.Text;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageAchiever : System.Web.UI.Page
    {
        //GroupPermissionInfo objGroupPermission;
        //SessionInfo objSessionInfo;
        //enum Status { Active = 4, PendingApproval = 3, InDevelopment = 2, Inactive = 1 }
        //private AchieverDAL dal = new AchieverDAL();
        //private Achiever _av;
        //private void SaveAV()
        //{
        //    Session["Achiever"] = _av;
        //    hidAVChanged.Value = "YES";
        //}
        //private void LoadAV()
        //{
        //    _av = (Achiever)Session["Achiever"];
        //}
        //protected void Page_Init(object sender, EventArgs e)
        //{
        //    BindCalendar();
        //}
        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    if (Session["GROUPPERMISSIONS"] != null)
        //    {
        //        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
        //        objSessionInfo = (SessionInfo)Session["UserSessionData"];
        //    }
        //    else
        //    {
        //        objGroupPermission = new GroupPermissionInfo();
        //        objGroupPermission.MANAGEACHIEVER = true;
        //        objSessionInfo = new SessionInfo();
        //        objSessionInfo.LoginName = "TEST";
        //    }
        //    if (!Page.IsPostBack)
        //    {
        //        if (!objGroupPermission.MANAGEACHIEVER)
        //            hidReadOnly.Value = "1";
        //        else
        //            hidReadOnly.Value = "0";

        //        if (Request.QueryString["ID"] == "")
        //        {
        //            Response.Redirect("ManagerRewardsRuleList.aspx");
        //            return;
        //        }
        //        else
        //        {
        //            hidAchieverID.Value = Request.QueryString["ID"];
        //            if (hidAchieverID.Value == "0")
        //            {
        //                _av = dal.NewAchiever();
        //                btnCancel.Enabled = false;
                        
        //            }
        //            else
        //            {
        //                _av = dal.GetAchiever(Convert.ToInt64(hidAchieverID.Value));
        //                if (_av.Status == Convert.ToInt64(Status.Active))
        //                    hidReadOnly.Value = "1";
        //                btnCancel.Enabled = true;
        //            }
        //        }
        //        _av.UpdatedBy = objSessionInfo.LoginName;
        //        BindEach();
        //        BindAVRedemptionExpirationPeriodType();
        //        BindEventListType();
        //        BindAVRedemptionType();
        //        BindAVStatus();
        //        BindAVEventScheduleType();
        //        BindEVAnchorMonth();
        //        BindEVEveryOrderType();
        //        BindEVEveryDayType();
        //        BindAVEventActionType();
        //        BindAVEventScheduleFrequency();

        //        Session["Achiever"] = _av;
        //        DisplayArchiever();
        //        hidAVPanel.Value = "Schedule";
        //        hidEVPanel.Value = "Schedule";
        //        //hidDebug.Value = "YES";
        //        DisplayPanel();
        //    }
        //    else
        //    {
        //        _av = (Achiever)Session["Achiever"];
        //    }
        //    lblMessage.Text = "";
        //    CheckSecurity();
        //}

        //#region Binding Lookup
        //private void BindCalendar()
        //{
        //    ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptAVFrom", ATI.Loyalty.Doorman.Common.Utility.addcalendar(txtAVFromDate), true);
        //    ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptAVTo", ATI.Loyalty.Doorman.Common.Utility.addcalendar(txtAVToDate), true);
        //    ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptFixedFrom", ATI.Loyalty.Doorman.Common.Utility.addcalendar(txtFixedFromDate), true);
        //    ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptFixedTo", ATI.Loyalty.Doorman.Common.Utility.addcalendar(txtFixedToDate), true);
        //}
        //private void BindEach()
        //{
        //    for (int i = 1; i <= 28; i++)
        //    {
        //        ddlEach.Items.Add(new ListItem(i.ToString()));
        //    }
        //    for (int i = 0; i < 28; i++)
        //    {
        //        rblEach.Items.Add(new ListItem("", i.ToString()));
        //    }
        //}
        //private void BindEventListType()
        //{
        //    ddlEventListType.DataSource = dal.GetAVEventListTypeList();
        //    ddlEventListType.DataTextField = "Name";
        //    ddlEventListType.DataValueField = "ID";
        //    ddlEventListType.DataBind();
        //}
        //private void BindAVEventActionType()
        //{
        //    ddlActionType.DataSource = dal.GetAVEventActionTypeList();
        //    ddlActionType.DataTextField = "Name";
        //    ddlActionType.DataValueField = "ID";
        //    ddlActionType.DataBind();
        //}
        //private void BindAVEventScheduleType()
        //{
        //    ddlPeriod.DataSource = dal.GetAVEventScheduleTypeList();
        //    ddlPeriod.DataTextField = "Name";
        //    ddlPeriod.DataValueField = "ID";
        //    ddlPeriod.DataBind();
        //}
        //private void BindEVAnchorMonth()
        //{
        //    ddlEVAnchorMonth.DataSource = dal.GetEVAnchormonthList();
        //    ddlEVAnchorMonth.DataTextField = "Name";
        //    ddlEVAnchorMonth.DataValueField = "ID";
        //    ddlEVAnchorMonth.DataBind();
        //}
        //private void BindEVEveryOrderType()
        //{
        //    ddlMonthlyOrderType.DataSource = dal.GetEVEveryOrderTypeList();
        //    ddlMonthlyOrderType.DataTextField = "Name";
        //    ddlMonthlyOrderType.DataValueField = "ID";
        //    ddlMonthlyOrderType.DataBind();
        //}
        //private void BindEVEveryDayType()
        //{
        //    ddlMonthlyDailyType.DataSource = dal.GetEVEveryDayTypeList();
        //    ddlMonthlyDailyType.DataTextField = "Name";
        //    ddlMonthlyDailyType.DataValueField = "ID";
        //    ddlMonthlyDailyType.DataBind();
        //}
        //private void BindAVEventScheduleFrequency()
        //{
        //    ddlFrequency.DataSource = dal.GetAVEventScheduleFrequencyList();
        //    ddlFrequency.DataTextField = "Name";
        //    ddlFrequency.DataValueField = "ID";
        //    ddlFrequency.DataBind();
        //}

        //private void BindAVRedemptionExpirationPeriodType()
        //{
        //    ddlAVRedemptionExpirationPeriodType.DataSource = dal.GetAVRedemptionExpirationPeriodTypeList();
        //    ddlAVRedemptionExpirationPeriodType.DataTextField = "Name";
        //    ddlAVRedemptionExpirationPeriodType.DataValueField = "ID";
        //    ddlAVRedemptionExpirationPeriodType.DataBind();
        //}
        //private void BindAVStatus()
        //{
        //    List<AVStatus> list = dal.GetAVStatusList();
        //    //if (_av.Status != 3)
        //    //{
        //    //    list.RemoveAt(3);
        //    //}
        //    ddlAVStatus.DataSource = list;
        //    ddlAVStatus.DataTextField = "Name";
        //    ddlAVStatus.DataValueField = "ID";
        //    ddlAVStatus.DataBind();
        //}

        //private void BindAVRedemptionType()
        //{
        //    ddlAVRedemptionType.DataSource = dal.GetAVRedemptionTypeList();
        //    ddlAVRedemptionType.DataTextField = "Name";
        //    ddlAVRedemptionType.DataValueField = "ID";
        //    ddlAVRedemptionType.DataBind();
        //}
        //private void BindCritierList()
        //{
        //    List<AVAchieverCriteria> list = dal.GetAVAchieverCriteriaList();
        //}
        //private void BindEvent()
        //{
        //    lstEvent.DataSource = null;
        //    lstEvent.ClearSelection();
        //    lstEvent.Items.Clear();
        //    lstEvent.DataSource = _av.AVEvents;
        //    lstEvent.DataTextField = "Name";
        //    lstEvent.DataValueField = "ID";
        //    if (_av.AVEvents.Count() > 0)
        //    {
        //        lstEvent.SelectedValue = _av.AVEvents[0].ID.ToString();
        //    }
        //    lstEvent.DataBind();
        //}
        //private void BindAVCriteria()
        //{
        //    grdAVCriteria.DataSource = _av.AchieverCriteriaList.FindAll(y => y.Active);
        //    grdAVCriteria.DataBind();
        //}
        //private void BindEVCriteria()
        //{
        //    if (hidEventID.Value != "")
        //    {
        //        grdEVCriteria.DataSource = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value)).EventCriteriaList.FindAll(y => y.Active);
        //        grdEVCriteria.DataBind();
        //    }
        //}
        //private void BindEVAction()
        //{
        //    if (hidEventID.Value != "")
        //    {
        //        grdEVAction.DataSource = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value)).EventActionList.FindAll(y => y.Active);
        //        grdEVAction.DataBind();
        //    }
        //}
        //#endregion

        //#region Display
        //private void DisplayEvent(string ID)
        //{
        //    AVEvent one;
        //    if (ID == "")
        //    {
        //        hidEventID.Value = "";
        //        lstEvent.SelectedIndex = -1;
        //        one = dal.NewEvent();

        //    }
        //    else
        //    {
        //        hidEventID.Value = ID;
        //        lstEvent.SelectedValue = ID;
        //        one = _av.AVEvents.Find(ev => ev.ID == Convert.ToInt64(ID));

        //    }
        //    // Schedule
        //    txtEventName.Text = one.Name;
        //    txtEventDescription.Text = one.Description;
        //    chkEventActive.Checked = one.Active;
        //    ddlPeriod.SelectedValue = Convert.ToInt64(one.EventScheduleType).ToString();
        //    ddlFrequency.SelectedValue = Convert.ToInt64(one.EventScheduleFrequencyType).ToString();

        //    if (one.EventScheduleType == EventScheduleType.Fixed)
        //    {
        //        if (one.EventFixedConfig == null) one.EventFixedConfig = new AVEventFixedConfig();
        //        txtFixedFromDate.Text = string.Format("{0:MM/dd/yyyy}", one.EventFixedConfig.FromDate);
        //        txtFixedFromTime.Text = string.Format("{0:hh:mm tt}", one.EventFixedConfig.FromDate);
        //        txtFixedToDate.Text = string.Format("{0:MM/dd/yyyy}", one.EventFixedConfig.ToDate);
        //        txtFixedToTime.Text = string.Format("{0:hh:mm tt}", one.EventFixedConfig.ToDate);
        //    }
        //    else
        //    {
        //        switch (one.EventScheduleFrequencyType)
        //        {
        //            case EventScheduleFrequencyType.Daily:
        //                if (one.EventRelativeDailyConfig == null) one.EventRelativeDailyConfig = new AVEventRelativeDailyConfig();
        //                txtDailyPeriodCount.Text = one.EventRelativeDailyConfig.PeriodCount.ToString();
        //                txtDailyFromTime.Text = string.Format("{0:hh:mm tt}", DateTime.Now.Date + one.EventRelativeDailyConfig.FromTime);
        //                txtDailyToTime.Text = string.Format("{0:hh:mm tt}", DateTime.Now.Date + one.EventRelativeDailyConfig.ToTime);
        //                break;
        //            case EventScheduleFrequencyType.Weekly:
        //                if (one.EventRelativeWeeklyConfig == null) one.EventRelativeWeeklyConfig = new AVEventRelativeWeeklyConfig();
        //                txtWeeklyPeriodCount.Text = one.EventRelativeWeeklyConfig.PeriodCount.ToString();
        //                txtWeeklyFromTime.Text = string.Format("{0:hh:mm tt}", DateTime.Now.Date + one.EventRelativeWeeklyConfig.FromTime);
        //                txtWeeklyToTime.Text = string.Format("{0:hh:mm tt}", DateTime.Now.Date + one.EventRelativeWeeklyConfig.ToTime);
        //                chkDay1.Checked = one.EventRelativeWeeklyConfig.Monday;
        //                chkDay2.Checked = one.EventRelativeWeeklyConfig.Tuesday;
        //                chkDay3.Checked = one.EventRelativeWeeklyConfig.Wednesday;
        //                chkDay4.Checked = one.EventRelativeWeeklyConfig.Thursday;
        //                chkDay5.Checked = one.EventRelativeWeeklyConfig.Friday;
        //                chkDay6.Checked = one.EventRelativeWeeklyConfig.Saturday;
        //                chkDay7.Checked = one.EventRelativeWeeklyConfig.Sunday;

        //                break;
        //            case EventScheduleFrequencyType.Monthly:
        //                if (one.EventRelativeMonthlyConfig == null) one.EventRelativeMonthlyConfig = new AVEventRelativeMonthlyConfig();
        //                txtMonthlyPeriodCount.Text = one.EventRelativeMonthlyConfig.PeriodCount.ToString();
        //                txtMonthlyFromTime.Text = string.Format("{0:hh:mm tt}", DateTime.Now.Date + one.EventRelativeMonthlyConfig.FromTime);
        //                txtMonthlyToTime.Text = string.Format("{0:hh:mm tt}", DateTime.Now.Date + one.EventRelativeMonthlyConfig.ToTime);
        //                rbEachSelected.SelectedValue = one.EventRelativeMonthlyConfig.EachSelected.ToString();
        //                if (!one.EventRelativeMonthlyConfig.EachSelected)
        //                {
        //                    ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlMonthlyDailyType, one.EventRelativeMonthlyConfig.EveryDayTypeID.ToString());
        //                    ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlMonthlyOrderType, one.EventRelativeMonthlyConfig.EveryOrderTypeID.ToString());
        //                }
        //                else
        //                {
        //                    ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlEach, one.EventRelativeMonthlyConfig.EachdayNumber.ToString());
        //                    rblEach.SelectedValue = (one.EventRelativeMonthlyConfig.EachdayNumber - 1).ToString();
        //                }
        //                ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlEVAnchorMonth, one.EventRelativeMonthlyConfig.AnchorMonthID.ToString());
        //                break;
        //        }
        //    }


        //    // Event List
        //    ReadOnlyEvList(one.tmp);
        //    chkEventListBased.Checked = one.ListExists;
        //    if (Convert.ToInt64(one.EventListType) != 0)
        //    {
        //        ddlEventListType.SelectedValue = Convert.ToInt64(one.EventListType).ToString();
        //    }
        //    if (one.InvitedPatrons == null) one.InvitedPatrons = new List<AVEventInvitedPatrons>();

        //    btnWhiteListCount.Text = one.WhiteListedPlayerCount.ToString();
        //    btnBlackListCount.Text = one.BlackListedPlayerCount.ToString();
        //    txtBrowserWhitelist.Text = btnWhiteListCount.Text;
        //    txtBrowserBlacklist.Text = btnBlackListCount.Text;
        //    txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
        //    txtFindPlayerBlacklist.Text = btnBlackListCount.Text;
        //    // Event Criteria
        //    BindEVCriteria();
        //    // Event Action
        //    BindEVAction();
        //    DisplayPanel();
        //}

        //private void ReadOnlyEvList(bool one)
        //{
        //    btnAddList.Enabled = !one;
        //    btnAddPlayer.Enabled = !one;
        //    btnClearList.Enabled = !one;
        //}


        //private void DisplayArchiever()
        //{
        //    hidAchieverID.Value = _av.ID.ToString();
        //    // Main
        //    txtAVName.Text = _av.Name;
        //    txtAVDescription.Text = _av.Description;
        //    // Schedule
        //    ddlAVStatus.SelectedValue = _av.Status.ToString();
        //    txtAVFromDate.Text = string.Format("{0:MM/dd/yyyy}", _av.FromDate);
        //    txtAVFromTime.Text = string.Format("{0:hh:mm tt}", _av.FromDate);
        //    txtAVToDate.Text = string.Format("{0:MM/dd/yyyy}", _av.ToDate);
        //    txtAVToTime.Text = string.Format("{0:hh:mm tt}", _av.ToDate);
        //    // Criteria
        //    BindAVCriteria();
        //    // Coniguration
        //    ddlAVRedemptionType.SelectedValue = _av.Redemption.ToString();
        //    txtAVRedemptionExpirationPeriod.Text = _av.RedemptionExpirationPeriod.ToString();
        //    ddlAVRedemptionExpirationPeriodType.SelectedValue = _av.RedemptionExpirationPeriodType.ToString();
        //    chkAwardOnTierChange.Checked = _av.PreventAwardOnTierChange;
        //    // Event
        //    BindEvent();
        //    DisplayEvent("");
        //    btnAVSchedule_Click(null, null);
        //    btnEventSchedule_Click(null, null);
        //}
        //#endregion

        //#region Saving
        //private bool SaveCurrentEvent()
        //{
        //    if (ValidEV())
        //    {
        //        AVEvent one;
        //        if (hidEventID.Value == "")
        //        {
        //            one = dal.NewEvent();
        //            _av.AVEvents.Add(one);
        //        }
        //        else
        //        {
        //            one = _av.AVEvents.Find(ev => ev.ID == Convert.ToInt64(hidEventID.Value));
        //        }
        //        one.Name = txtEventName.Text;
        //        one.Description = txtEventDescription.Text;
        //        one.Active = chkEventActive.Checked;
        //        one.update = true;
        //        one.UpdatedBy = objSessionInfo.LoginName;
        //        one.AchieverID = Convert.ToInt64(hidAchieverID.Value);
        //        one.EventScheduleType = (EventScheduleType)Convert.ToInt64(ddlPeriod.SelectedValue);
        //        one.EventScheduleFrequencyType = (EventScheduleFrequencyType)Convert.ToInt64(ddlFrequency.SelectedValue);
        //        if (one.EventScheduleType == Rewards.Data.Achiever.EventScheduleType.Fixed)
        //        {
        //            one.EventFixedConfig = new AVEventFixedConfig();
        //            one.EventFixedConfig.EventID = one.ID;
        //            one.EventFixedConfig.FromDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtFixedFromDate.Text, txtFixedFromTime.Text);
        //            one.EventFixedConfig.ToDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtFixedToDate.Text, txtFixedToTime.Text); ;
        //            one.EventFixedConfig.Active = true;
        //            //one.EventFixedConfig = null;
        //            one.EventRelativeDailyConfig = null;
        //            one.EventRelativeMonthlyConfig = null;
        //            one.EventRelativeWeeklyConfig = null;
        //        }
        //        else
        //        {
        //            switch (one.EventScheduleFrequencyType)
        //            {
        //                case EventScheduleFrequencyType.Daily:
        //                    if (one.EventRelativeDailyConfig == null) one.EventRelativeDailyConfig = new AVEventRelativeDailyConfig();
        //                    one.EventRelativeDailyConfig.EventID = one.ID;
        //                    one.EventRelativeDailyConfig.Active = true;
        //                    one.EventRelativeDailyConfig.PeriodCount = Convert.ToInt64(txtDailyPeriodCount.Text);
        //                    one.EventRelativeDailyConfig.FromTime = Convert.ToDateTime(txtDailyFromTime.Text).TimeOfDay;
        //                    one.EventRelativeDailyConfig.ToTime = Convert.ToDateTime(txtDailyToTime.Text).TimeOfDay;
        //                    one.EventFixedConfig = null;
        //                    //one.EventRelativeDailyConfig = null;
        //                    one.EventRelativeMonthlyConfig = null;
        //                    one.EventRelativeWeeklyConfig = null;
        //                    break;
        //                case EventScheduleFrequencyType.Weekly:
        //                    if (one.EventRelativeWeeklyConfig == null) one.EventRelativeWeeklyConfig = new AVEventRelativeWeeklyConfig();
        //                    one.EventRelativeWeeklyConfig.PeriodCount = Convert.ToInt64(txtWeeklyPeriodCount.Text);
        //                    one.EventRelativeWeeklyConfig.FromTime = Convert.ToDateTime(txtWeeklyFromTime.Text).TimeOfDay;
        //                    one.EventRelativeWeeklyConfig.ToTime = Convert.ToDateTime(txtWeeklyToTime.Text).TimeOfDay;
        //                    one.EventRelativeWeeklyConfig.Monday = chkDay1.Checked;
        //                    one.EventRelativeWeeklyConfig.Tuesday = chkDay2.Checked;
        //                    one.EventRelativeWeeklyConfig.Wednesday = chkDay3.Checked;
        //                    one.EventRelativeWeeklyConfig.Thursday = chkDay4.Checked;
        //                    one.EventRelativeWeeklyConfig.Friday = chkDay5.Checked;
        //                    one.EventRelativeWeeklyConfig.Saturday = chkDay6.Checked;
        //                    one.EventRelativeWeeklyConfig.Sunday = chkDay7.Checked;
        //                    one.EventRelativeWeeklyConfig.Active = true;
        //                    one.EventRelativeWeeklyConfig.UpdatedBy = objSessionInfo.LoginName;
        //                    one.EventFixedConfig = null;
        //                    one.EventRelativeDailyConfig = null;
        //                    one.EventRelativeMonthlyConfig = null;
        //                    //one.EventRelativeWeeklyConfig = null;
        //                    break;
        //                case EventScheduleFrequencyType.Monthly:
        //                    if (one.EventRelativeMonthlyConfig == null) one.EventRelativeMonthlyConfig = new AVEventRelativeMonthlyConfig();
        //                    one.EventRelativeMonthlyConfig.PeriodCount = Convert.ToInt64(txtMonthlyPeriodCount.Text);
        //                    one.EventRelativeMonthlyConfig.FromTime = Convert.ToDateTime(txtMonthlyFromTime.Text).TimeOfDay;
        //                    one.EventRelativeMonthlyConfig.ToTime = Convert.ToDateTime(txtMonthlyToTime.Text).TimeOfDay;
        //                    one.EventRelativeMonthlyConfig.EachSelected = Convert.ToBoolean(rbEachSelected.SelectedValue);
        //                    one.EventRelativeMonthlyConfig.AnchorMonthID = Convert.ToInt64(ddlEVAnchorMonth.SelectedValue);
        //                    if (!one.EventRelativeMonthlyConfig.EachSelected)
        //                    {
        //                        one.EventRelativeMonthlyConfig.EveryDayTypeID = Convert.ToInt64(ddlMonthlyDailyType.SelectedValue);
        //                        one.EventRelativeMonthlyConfig.EveryOrderTypeID = Convert.ToInt64(ddlMonthlyOrderType.SelectedValue);
        //                    }
        //                    else
        //                    {
        //                        one.EventRelativeMonthlyConfig.EveryDayTypeID = Convert.ToInt64(ddlMonthlyDailyType.SelectedValue);
        //                        one.EventRelativeMonthlyConfig.EveryOrderTypeID = Convert.ToInt64(ddlMonthlyOrderType.SelectedValue);
        //                        //one.EventRelativeMonthlyConfig.EachdayNumber = Convert.ToInt64(ddlEach.SelectedValue);
        //                        one.EventRelativeMonthlyConfig.EachdayNumber = Convert.ToInt64(rblEach.SelectedValue) + 1;
        //                    }
        //                    one.EventRelativeMonthlyConfig.Active = true;
        //                    one.EventRelativeMonthlyConfig.UpdatedBy = objSessionInfo.LoginName;
        //                    one.EventFixedConfig = null;
        //                    one.EventRelativeDailyConfig = null;
        //                    //one.EventRelativeMonthlyConfig = null;
        //                    one.EventRelativeWeeklyConfig = null;
        //                    break;
        //            }
        //        }
        //        one.EventListType = (EventListType)Convert.ToInt64(ddlEventListType.SelectedValue);
        //        one.ListExists = chkEventListBased.Checked;

        //        SaveAV();
        //        BindEvent();
        //        //DisplayEvent(one.ID.ToString());
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}
        //private bool SaveCurrentAchiever()
        //{
        //    if (!ValidAV()) return false;
        //    if (txtEventName.Text == "" && hidEventID.Value != "")
        //    {
        //        lblMessage.Text = "Event Name required";
        //        return false;
        //    }
        //    if (txtEventName.Text != "")
        //    {
        //        if (!SaveCurrentEvent()) return false;
        //    }
        //    // Main
        //    _av.Name = txtAVName.Text;
        //    _av.Description = txtAVDescription.Text;
        //    // Schedule
        //    _av.Status = Convert.ToInt64(ddlAVStatus.SelectedValue);
        //    _av.FromDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtAVFromDate.Text, txtAVFromTime.Text);
        //    _av.ToDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtAVToDate.Text, txtAVToTime.Text);
        //    // Criteria

        //    // Coniguration
        //    _av.Redemption = Convert.ToInt64(ddlAVRedemptionType.SelectedValue);
        //    _av.RedemptionExpirationPeriod = Convert.ToInt32(txtAVRedemptionExpirationPeriod.Text);
        //    _av.RedemptionExpirationPeriodType = Convert.ToInt64(ddlAVRedemptionExpirationPeriodType.SelectedValue);
        //    _av.PreventAwardOnTierChange = chkAwardOnTierChange.Checked;

        //    _av.UpdatedBy = objSessionInfo.LoginName;
        //    _av.update = true;
        //    try
        //    {
        //        Achiever savedAV = dal.SaveAchiever(_av);
        //        if (savedAV != null)
        //        {
        //            _av = savedAV;
        //        }
        //        else
        //        {
        //            lblMessage.Text = "Error Saving Achiever";
        //            return false;
        //        }
        //        SaveAV();
        //    }
        //    catch (Exception ex)
        //    {
        //        lblMessage.Text = ex.Message;
        //        return false;
        //    }

        //    return true;
        //}

        //private bool ValidAV()
        //{
        //    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtAVName, "Name", lblMessage)) return false;
        //    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtAVDescription, "Dscription", lblMessage)) return false;
        //    if (ATI.Loyalty.Doorman.Common.Utility.IsValidFromTo(txtAVFromDate, txtAVFromTime, txtAVToDate, txtAVToTime, "Achiever Schedule", lblMessage)) return false;
        //    return true;
        //}

        //private bool ValidEV()
        //{
        //    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtEventDescription, "Event Description", lblMessage)) return false;
        //    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtEventName, "Event Name", lblMessage)) return false;
        //    //if (ATI.Loyalty.Doorman.Common.Utility.IsSelected(ddlTier1, "Tier", lblMessage)) return false;
        //    //if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtBaseEarnings, "Base Earnings", lblMessage)) return false;
        //    if ((EventScheduleType)Convert.ToInt64(ddlPeriod.SelectedValue) == EventScheduleType.Fixed)
        //    {
        //        if (ATI.Loyalty.Doorman.Common.Utility.IsValidFromTo(txtFixedFromDate, txtFixedFromTime, txtFixedToDate, txtFixedToTime, "Fixed Schedule", lblMessage)) return false;
        //    }
        //    else
        //    {
        //        switch ((EventScheduleFrequencyType)Convert.ToInt64(ddlFrequency.SelectedValue))
        //        {
        //            case EventScheduleFrequencyType.Daily:
        //                if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtDailyPeriodCount, "Every", lblMessage)) return false;
        //                if (ATI.Loyalty.Doorman.Common.Utility.IsValidFromTo(txtDailyFromTime, txtDailyToTime, "Daily Time", lblMessage)) return false;
        //                break;
        //            case EventScheduleFrequencyType.Weekly:
        //                if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtWeeklyPeriodCount, "Every", lblMessage)) return false;
        //                if (ATI.Loyalty.Doorman.Common.Utility.IsValidFromTo(txtWeeklyFromTime, txtWeeklyToTime, "Weekly Time", lblMessage)) return false;
        //                if (!(chkDay1.Checked || chkDay2.Checked || chkDay3.Checked || chkDay4.Checked || chkDay5.Checked || chkDay6.Checked || chkDay7.Checked))
        //                {
        //                    lblMessage.Text = "You need select at least one day!";
        //                    return false;
        //                }
        //                break;
        //            case EventScheduleFrequencyType.Monthly:
        //                if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtMonthlyPeriodCount, "Every", lblMessage)) return false;
        //                if (ATI.Loyalty.Doorman.Common.Utility.IsValidFromTo(txtMonthlyFromTime, txtMonthlyToTime, "Monthly Time", lblMessage)) return false;
        //                break;
        //        }
        //    }
        //    return true;
        //}

        //#endregion

        //#region Add/Edit Achiever Criteria
        //protected void ucAV_OnCriteria(object sender, ucAVCriteria.CriteriaEventArgs e)
        //{
        //    if (e != null)
        //    {
        //        if (hidAVCriteriaID.Value == "")
        //        {
        //            AVAchieverCriteria one = new AVAchieverCriteria();
        //            one.AchieverID = _av.ID;
        //            one.Active = true;
        //            one.tmp = true;
        //            one.ID = dal.RandomID();
        //            one.CriteriaType = e.CriteriaType;
        //            one.Criteria = e.Criteria;
        //            one.CriteriaID = one.Criteria.ID;
        //            one.CriteriaValue = e.CriteriaValue;
        //            _av.AchieverCriteriaList.Add(one);
        //        }
        //        else
        //        {
        //            AVAchieverCriteria one = _av.AchieverCriteriaList.Find(x => x.ID == Convert.ToInt64(hidAVCriteriaID.Value));
        //            one.CriteriaType = e.CriteriaType;
        //            one.Criteria = e.Criteria;
        //            one.CriteriaID = one.Criteria.ID;
        //            one.CriteriaValue = e.CriteriaValue;
        //        }
        //        Session["Achiever"] = _av;
        //        //DisplayArchiever();
        //        BindAVCriteria();
        //    }
        //    wdwAVCriteria.Visible = false;
        //}
        //protected void btnAddAVCriteria_Click(object sender, ImageClickEventArgs e)
        //{
        //    hidAVCriteriaID.Value = "";
        //    AVCriteriaType criteriaType = dal.GetAVCriteriaType()[0];
        //    AVCriteria criteria = new AVCriteria();
        //    ucAVCriteria1.LoadCriteria(criteriaType, criteria, "");
        //    wdwAVCriteria.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwAVCriteria.Visible = true;
        //}
        //protected void btnAVCriteriaEdit_Click(object sender, ImageClickEventArgs e)
        //{
        //    ImageButton btnEdit = sender as ImageButton;
        //    GridViewRow row = (GridViewRow)btnEdit.NamingContainer;
        //    hidAVCriteriaID.Value = row.Cells[0].Text;
        //    AVAchieverCriteria one = _av.AchieverCriteriaList.Find(x => x.ID == Convert.ToInt64(hidAVCriteriaID.Value));
        //    ucAVCriteria1.LoadCriteria(one.CriteriaType, one.Criteria, one.CriteriaValue);
        //    wdwAVCriteria.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwAVCriteria.Visible = true;
        //}
        //protected void btnAVCriteriaDelete_Click(object sender, ImageClickEventArgs e)
        //{
        //    ImageButton btnClicked = sender as ImageButton;
        //    GridViewRow row = (GridViewRow)btnClicked.NamingContainer;
        //    hidAVCriteriaID.Value = row.Cells[0].Text;
        //    AVAchieverCriteria one = _av.AchieverCriteriaList.Find(x => x.ID == Convert.ToInt64(hidAVCriteriaID.Value));
        //    one.Active = false;
        //    one.update = true;
        //    _av.update = true;
        //    BindAVCriteria();
        //}
        //#endregion

        //#region Event List
        //#region Add List
        //protected void btnUploadAdd_Click(object sender, EventArgs e)
        //{
        //    if (FileUpload1.HasFile)
        //    {
        //        System.IO.Stream myStream;
        //        Int32 fileLen;
        //        StringBuilder displayString = new StringBuilder();
        //        // Get the length of the file.
        //        fileLen = FileUpload1.PostedFile.ContentLength;
        //        // Display the length of the file in a label.
        //        //LengthLabel.Text = "The length of the file is " + fileLen.ToString() + " bytes.";
        //        // Create a byte array to hold the contents of the file.
        //        Byte[] Input = new Byte[fileLen];
        //        // Initialize the stream to read the uploaded file.
        //        myStream = FileUpload1.FileContent;
        //        // Read the file into the byte array.
        //        myStream.Read(Input, 0, fileLen);
        //        // Copy the byte array to a string.
        //        for (int loop1 = 0; loop1 < fileLen; loop1++)
        //        {
        //            displayString.Append(Convert.ToChar(Input[loop1]).ToString());
        //        }
        //        ProcessingUploadedFile(displayString.ToString());
        //        wdwUpload.Visible = false;
        //    }
        //}
        //private void ProcessingUploadedFile(string uploadfilecontent)
        //{
        //    string[] line = uploadfilecontent.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        //    AVEvent oneEvent = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value));
        //    AVEventInvitedPatronsRun oneRun = new AVEventInvitedPatronsRun();
        //    oneRun.tmp = true;
        //    oneRun.ID = dal.RandomID();
        //    oneRun.ListFile = FileUpload1.FileName;
        //    oneRun.EventID = oneEvent.ID;
        //    oneRun.RunDate = DateTime.Now;
        //    oneRun.update = true;
        //    oneRun.User = objSessionInfo.LoginName;

        //    //dal.BeginAchieverEventInvitedPatronsRun(oneRun);

        //    oneEvent.InvitedPatronsRun.Add(oneRun);

        //    foreach (string row in line)
        //    {
        //        AVEventInvitedPatrons one = new AVEventInvitedPatrons();
        //        one.BlackListed = (rbWhitelist.SelectedValue == "1");
        //        one.EventID = oneRun.EventID;
        //        one.InvitedDate = oneRun.RunDate;
        //        one.RunID = oneRun.ID;
        //        string externalPlayerID = string.Empty;
        //        if ((EventListType)Convert.ToInt64(ddlEventListType.SelectedValue) == EventListType.ParticipationOnly)
        //        {
        //            one.UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(row, out externalPlayerID);
        //            one.CriteriaID = null;
        //            one.CriteriaValue = "";
        //        }
        //        else
        //        {
        //            string[] row1 = row.Split(',');
        //            one.UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(row1[0],out externalPlayerID);
        //            one.CriteriaID = Convert.ToInt64(row1[1]);
        //            one.CriteriaValue = row1[2];
        //        }
        //        //dal.AddAchieverEventInvitedPatron(oneRun.ID, oneRun.EventID, one);
        //        oneEvent.InvitedPatrons.Add(one);
        //    }
        //    dal.CompleteAchieverEventInvitedPatronsRun(oneRun.ID);
            

        //    Session["Achiever"] = _av;
        //    oneEvent.WhiteListedPlayerCount = dal.GetInvitedPlayersCount(oneEvent.ID, false);
        //    btnWhiteListCount.Text = oneEvent.WhiteListedPlayerCount.ToString();
        //    txtBrowserWhitelist.Text = btnWhiteListCount.Text;
        //    txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
        //    oneEvent.BlackListedPlayerCount = dal.GetInvitedPlayersCount(oneEvent.ID, true);
        //    btnBlackListCount.Text = oneEvent.BlackListedPlayerCount.ToString();
        //    txtBrowserBlacklist.Text = btnBlackListCount.Text;
        //    txtFindPlayerBlacklist.Text = btnBlackListCount.Text;

        //}
        //protected void btnAddList_Click(object sender, ImageClickEventArgs e)
        //{
        //    FileUpload1.Attributes.Clear();
        //    wdwUpload.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwUpload.Visible = true;
        //}
        //protected void btnUploadCancel_Click(object sender, EventArgs e)
        //{
        //    wdwUpload.Visible = false;
        //}
        //#endregion

        //#region Clear List
        //protected void btnClearCancel_Click(object sender, EventArgs e)
        //{
        //    wdwClear.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        //    wdwClear.Visible = false;
        //}
        //protected void btnClearYes_Click(object sender, EventArgs e)
        //{
        //    AVEvent oneEvent = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value));
        //    oneEvent.InvitedPatrons.Clear();
        //    oneEvent.InvitedPatronsRun.Clear();
        //    dal.ClearAchieverEventInvitedPatrons(oneEvent.ID);
        //    SaveAV();
        //    btnWhiteListCount.Text = oneEvent.InvitedPatrons.FindAll(x => !x.BlackListed).Count().ToString();
        //    btnBlackListCount.Text = oneEvent.InvitedPatrons.FindAll(x => x.BlackListed).Count().ToString();
        //    txtBrowserWhitelist.Text = btnWhiteListCount.Text;
        //    txtBrowserBlacklist.Text = btnBlackListCount.Text;
        //    txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
        //    txtFindPlayerBlacklist.Text = btnBlackListCount.Text;
        //    wdwClear.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        //    wdwClear.Visible = false;
        //}
        //protected void btnClearList_Click(object sender, ImageClickEventArgs e)
        //{
        //    wdwClear.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwClear.Visible = true;
        //}
        //#endregion

        //#region Add Player
        //protected void btnAddPlayerCancel_Click(object sender, ImageClickEventArgs e)
        //{
        //    wdwAddPlayer.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        //    wdwAddPlayer.Visible = false;
        //}
        //protected void btnAddPlayer_Click(object sender, ImageClickEventArgs e)
        //{
        //    txtAddPlayerPlayerID.Text = "";
        //    if ((EventListType)Convert.ToInt64(ddlEventListType.SelectedValue) == EventListType.ParticipationOnly)
        //    {
        //        pnlAddPlayerCriteria.Visible = false;
        //    }
        //    else
        //    {
        //        pnlAddPlayerCriteria.Visible = true;
        //        ddlAddPlayerCriteria.DataSource = dal.GetAVCriteria(null, 1);
        //        ddlAddPlayerCriteria.DataTextField = "Name";
        //        ddlAddPlayerCriteria.DataValueField = "ID";
        //        ddlAddPlayerCriteria.DataBind();
        //        ddlAddPlayerCriteria.SelectedIndex = 0;
        //        ddlAddPlayerCriteria_SelectedIndexChanged(null, null);
        //        txtAddPlayerValue.Text = "";
        //    }
        //    imgAddPlayer.Visible = false;
        //    btnAddPlayerSave.Visible = true;
        //    btnAddPlayerCancel.ImageUrl = "~/Images/Achiever/buttonCancel.png";
        //    lblAddPlayerMessage.Text = "";
        //    wdwAddPlayer.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwAddPlayer.Visible = true;
        //}
        //protected void ddlAddPlayerCriteria_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    AVCriteria one1 = dal.GetAVCriteria(null, 1).Find(xx => xx.ID == Convert.ToInt64(ddlAddPlayerCriteria.SelectedValue));
        //    if (one1.DataEntryType == AVDataEntryType.DropDown)
        //    {
        //        ddlAddPlayerValue.Visible = true;
        //        ddlAddPlayerValue.DataSource = dal.GetAVCriteriaValueList(one1.ListQuery);
        //        ddlAddPlayerValue.DataTextField = "Name";
        //        ddlAddPlayerValue.DataValueField = "ID";
        //        ddlAddPlayerValue.DataBind();
        //        txtAddPlayerValue.Visible = false;
        //    }
        //    else
        //    {
        //        ddlAddPlayerValue.Visible = false;
        //        txtAddPlayerValue.Visible = true;
        //        txtAddPlayerValue.Text = "";
        //    }
        //}

        //protected void btnAddPlayerSave_Click(object sender, ImageClickEventArgs e)
        //{
        //    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtAddPlayerPlayerID, "Player ID", lblAddPlayerMessage)) return;
        //    string externalPlayerID = string.Empty;
        //    AVEvent oneEvent = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value));
        //    AVEventInvitedPatrons one = new AVEventInvitedPatrons();
        //    one.BlackListed = (rbWhitelist.SelectedValue == "1");
        //    one.EventID = oneEvent.ID;
        //    one.InvitedDate = DateTime.Now;
        //    one.RunID = 0;
        //    one.UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtAddPlayerPlayerID.Text,out externalPlayerID);
        //    long playerId = dal.FindPlayerID(one.UniversalPlayerID);
        //    if (playerId == 0)
        //    {
        //        lblAddPlayerMessage.Text = "Player Not Found";
        //        return;
        //    }
        //    if ((EventListType)Convert.ToInt64(ddlEventListType.SelectedValue) == EventListType.ActionCriteriaInList)
        //    {
        //        //if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtAddPlayerValue, "Criteria Value", lblAddPlayerMessage)) return;
        //        one.CriteriaID = Convert.ToInt64(ddlAddPlayerCriteria.SelectedValue);
        //        AVCriteria one1 = dal.GetAVCriteria(null, 1).Find(xx => xx.ID == Convert.ToInt64(ddlAddPlayerCriteria.SelectedValue));
        //        one.CriteriaValue = (one1.DataEntryType == AVDataEntryType.DropDown) ? ddlAddPlayerValue.Text : txtAddPlayerValue.Text;
        //    }
        //    else
        //    {
        //        one.CriteriaID = null;
        //        one.CriteriaValue = "";
        //    }
        //    one.BlackListed = chkAddPlayerBlacklist.Checked;
        //    //dal.AddAchieverEventInvitedPatron(0, oneEvent.ID, one);
        //    oneEvent.InvitedPatrons.Add(one);
        //    oneEvent.WhiteListedPlayerCount = dal.GetInvitedPlayersCount(oneEvent.ID, false);
        //    btnWhiteListCount.Text = oneEvent.WhiteListedPlayerCount.ToString();
        //    txtBrowserWhitelist.Text = btnWhiteListCount.Text;
        //    txtFindPlayerWhitelist.Text = btnWhiteListCount.Text;
        //    oneEvent.BlackListedPlayerCount = dal.GetInvitedPlayersCount(oneEvent.ID, true);
        //    btnBlackListCount.Text = oneEvent.BlackListedPlayerCount.ToString();
        //    txtBrowserBlacklist.Text = btnBlackListCount.Text;
        //    txtFindPlayerBlacklist.Text = btnBlackListCount.Text;
        //    SaveAV();

        //    imgAddPlayer.Visible = true;
        //    imgAddPlayer.ImageUrl = "~/Images/Achiever/indicatorCheckBox.png";
        //    lblAddPlayerMessage.Text = "";
        //    btnAddPlayerCancel.ImageUrl = "~/Images/Achiever/buttonClose.png";
        //    btnAddPlayerSave.Visible = false;

        //}
        //#endregion

        //#region Find Player
        //protected void btnFindPlayer_Click(object sender, ImageClickEventArgs e)
        //{
        //    txtFindPlayerPlayerID.Text = "";
        //    wdwFindPlayer.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwFindPlayer.Visible = true;
        //}
        //protected void btnFindPlayerSave_Click(object sender, ImageClickEventArgs e)
        //{
        //    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtFindPlayerPlayerID, "Player ID", lblFindPlayerMessage)) return;
        //    AVEvent oneEvent = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value));
        //    //long PlayerID = dal.FindPlayerID(txtFindPlayerPlayerID.Text);
        //    //if (PlayerID == 0)
        //    //{
        //    //    lblFindPlayerMessage.Text = "Player Not Found";
        //    //    return;
        //    //}
        //    string externalPlayerID = string.Empty;
        //    wdgList.ClearDataSource();
        //    wdgList.DataSource = dal.ListPlayerInvitedEvents(Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtFindPlayerPlayerID.Text,out externalPlayerID), Convert.ToInt64(hidAchieverID.Value), 100, 1);
        //    wdgList.DataBind();
        //    wdwFindPlayerList.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwFindPlayerList.Visible = true;
        //}
        //protected void btnFindPlayerCancel_Click(object sender, ImageClickEventArgs e)
        //{
        //    wdwFindPlayer.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        //    wdwFindPlayer.Visible = false;

        //}

        //protected void btnWhiteListCount_Click(object sender, EventArgs e)
        //{
        //    //wdgBrowserList.ClearDataSource();
        //    //List<PlayerAchieverEventInvitation> list = dal.ListInvitedPlayers(Convert.ToInt64(hidEventID.Value), false, 10000, 1);
        //    //Session["BrowserList"] = list;
        //    //wdgBrowserList.DataSource = list;
        //    //wdgBrowserList.DataBind();
        //    Session["EventID"] = Convert.ToInt64(hidEventID.Value);
        //    Session["BlackList"] = false;
        //    wdwBrowserList.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwBrowserList.Visible = true;
        //}
        //protected void btnBlackListCount_Click(object sender, EventArgs e)
        //{
        //    Session["EventID"] = Convert.ToInt64(hidEventID.Value);
        //    Session["BlackList"] = true;
        //    wdwBrowserList.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwBrowserList.Visible = true;
        //}
        //#endregion


        //#endregion

        //#region Add/Edit Event Criteria
        //protected void ucEV_OnCriteria(object sender, ucAVCriteria.CriteriaEventArgs e)
        //{
        //    if (e != null)
        //    {
        //        if (hidEventID.Value != "")
        //        {
        //            AVEvent _ev = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value));
        //            if (hidEVCriteriaID.Value == "")
        //            {

        //                AVEventCriteria one = new AVEventCriteria();
        //                one.EventID = _ev.ID;
        //                one.Active = true;
        //                one.tmp = true;
        //                one.ID = dal.RandomID();
        //                one.CriteriaType = e.CriteriaType;
        //                one.Criteria = e.Criteria;
        //                one.CriteriaID = one.Criteria.ID;
        //                one.CriteriaValue = e.CriteriaValue;
        //                one.update = true;
        //                _ev.EventCriteriaList.Add(one);
        //            }
        //            else
        //            {
        //                AVEventCriteria one = _ev.EventCriteriaList.Find(x => x.ID == Convert.ToInt64(hidEVCriteriaID.Value));
        //                one.CriteriaType = e.CriteriaType;
        //                one.Criteria = e.Criteria;
        //                one.CriteriaID = one.Criteria.ID;
        //                one.CriteriaValue = e.CriteriaValue;
        //                one.update = true;
        //            }

        //            SaveAV();
        //            //DisplayArchiever();
        //            BindEVCriteria();
        //        }
        //    }
        //    wdwEVCriteria.Visible = false;
        //}
        //protected void btnAddEVCriteria_Click(object sender, ImageClickEventArgs e)
        //{
        //    hidEVCriteriaID.Value = "";
        //    AVCriteriaType criteriaType = dal.GetAVCriteriaType()[0];
        //    AVCriteria criteria = new AVCriteria();
        //    ucEVCriteria1.LoadCriteria(criteriaType, criteria, "");
        //    wdwEVCriteria.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwEVCriteria.Visible = true;
        //}
        //protected void btnEVCriteriaEdit_Click(object sender, ImageClickEventArgs e)
        //{
        //    if (hidEventID.Value != "")
        //    {
        //        AVEvent _ev = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value));
        //        ImageButton btnEdit = sender as ImageButton;
        //        GridViewRow row = (GridViewRow)btnEdit.NamingContainer;
        //        hidEVCriteriaID.Value = row.Cells[0].Text;
        //        AVEventCriteria one = _ev.EventCriteriaList.Find(x => x.ID == Convert.ToInt64(hidEVCriteriaID.Value));
        //        ucEVCriteria1.LoadCriteria(one.CriteriaType, one.Criteria, one.CriteriaValue);
        //        wdwEVCriteria.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //        wdwEVCriteria.Visible = true;
        //    }
        //}
        //protected void btnEVCriteriaDelete_Click(object sender, ImageClickEventArgs e)
        //{
        //    if (hidEventID.Value != "")
        //    {
        //        AVEvent _ev = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value));
        //        ImageButton btnClicked = sender as ImageButton;
        //        GridViewRow row = (GridViewRow)btnClicked.NamingContainer;
        //        hidEVCriteriaID.Value = row.Cells[0].Text;
        //        AVEventCriteria one = _ev.EventCriteriaList.Find(x => x.ID == Convert.ToInt64(hidEVCriteriaID.Value));
        //        one.Active = false;
        //        one.update = true;
        //        _ev.update = true;
        //        BindEVCriteria();
        //    }
        //}
        //#endregion

        //#region Add/Edit Event Action
        //protected void btnActionSave_Click(object sender, EventArgs e)
        //{
        //    if (hidEventID.Value != "")
        //    {
        //        AVEvent _ev = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value));
        //        if (hidEVActionID.Value == "")
        //        {

        //            AVEventAction one = new AVEventAction();
        //            one.ActionType = (EventActionType)Convert.ToInt64(ddlActionType.SelectedValue);
        //            one.Active = true;
        //            one.tmp = true;
        //            one.ID = dal.RandomID();
        //            if (one.ActionType == EventActionType.IssuePrize)
        //            {
        //                one.ActionPrize = new AVEventPrize();
        //                one.ActionPrize.PrizeActionID = Convert.ToInt64(ddlAction.SelectedValue);
        //                one.ActionPrize.EventID = _ev.ID;
        //                one.ActionPrize.Active = true;
        //                one.ActionPrize.PrizeAction = dal.GetAVPrizeActionList().Find(x => x.ID == one.ActionPrize.PrizeActionID);
        //                one.ActionPrize.PrizePrint = chkPrintForm.Checked;
        //                one.ActionPrize.RedeemedMessage = txtRedeemed.Text;
        //                one.ActionPrize.RedeemedFailedMessage = txtNotRedeemed.Text;
        //                one.ActionPrize.TemplateID = Convert.ToInt64(ddlActionTemplate.SelectedValue);
        //                one.ActionPrize.UpdatedBy = objSessionInfo.LoginName;
        //            }
        //            else
        //            {
        //                one.ActionEmail = new AVEventEmail();
        //                one.ActionEmail.EmailActionID = Convert.ToInt64(ddlAction.SelectedValue);
        //                one.ActionEmail.EventID = _ev.ID;
        //                one.ActionEmail.Active = true;
        //                one.ActionEmail.EmailAction = dal.GetAVEmailActionList().Find(x => x.ID == one.ActionEmail.EmailActionID);
        //                one.ActionEmail.TemplateID = Convert.ToInt64(ddlActionTemplate.SelectedValue);
        //                one.ActionEmail.UpdatedBy = objSessionInfo.LoginName;
        //            }
        //            _ev.EventActionList.Add(one);
        //            _ev.update = true;
        //            _ev.UpdatedBy = objSessionInfo.LoginName;
        //        }
        //        else
        //        {
        //            AVEventAction one = _ev.EventActionList.Find(x => x.ID == Convert.ToInt64(hidEVActionID.Value));
        //            one.ActionType = (EventActionType)Convert.ToInt64(ddlActionType.SelectedValue);
        //            if (one.ActionType == EventActionType.IssuePrize)
        //            {
        //                if (one.ActionPrize == null) one.ActionPrize = new AVEventPrize();
        //                one.ActionPrize.PrizeActionID = Convert.ToInt64(ddlAction.SelectedValue);
        //                one.ActionPrize.EventID = _ev.ID;
        //                one.ActionPrize.Active = true;
        //                one.ActionPrize.PrizeAction = dal.GetAVPrizeActionList().Find(x => x.ID == one.ActionPrize.PrizeActionID);
        //                one.ActionPrize.PrizePrint = chkPrintForm.Checked;
        //                one.ActionPrize.RedeemedMessage = txtRedeemed.Text;
        //                one.ActionPrize.RedeemedFailedMessage = txtNotRedeemed.Text;
        //                one.ActionPrize.TemplateID = Convert.ToInt64(ddlActionTemplate.SelectedValue);
        //                one.ActionPrize.UpdatedBy = objSessionInfo.LoginName;
        //            }
        //            else
        //            {
        //                if (one.ActionEmail == null) one.ActionEmail = new AVEventEmail();
        //                one.ActionEmail.EmailActionID = Convert.ToInt64(ddlAction.SelectedValue);
        //                one.ActionEmail.EventID = _ev.ID;
        //                one.ActionEmail.Active = true;
        //                one.ActionEmail.EmailAction = dal.GetAVEmailActionList().Find(x => x.ID == one.ActionEmail.EmailActionID);
        //                one.ActionEmail.TemplateID = Convert.ToInt64(ddlActionTemplate.SelectedValue);
        //                one.ActionEmail.UpdatedBy = objSessionInfo.LoginName;
        //            }
        //            one.update = true;
        //            one.UpdatedBy = objSessionInfo.LoginName;
        //        }
        //        SaveAV();
        //        BindEVAction();
        //    }
        //    wdwAction.Visible = false;
        //}
        //protected void btnActionCancel_Click(object sender, EventArgs e)
        //{
        //    wdwAction.Visible = false;
        //}
        //protected void btnAddEVAction_Click(object sender, EventArgs e)
        //{
        //    hidEVActionID.Value = "";
        //    ddlActionType.SelectedValue = "1";
        //    ddlActionType_SelectedIndexChanged(null, null);
        //    chkPrintForm.Checked = true;
        //    txtRedeemed.Text = "";
        //    txtNotRedeemed.Text = "";
        //    wdwAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwAction.Visible = true;
        //}
        //protected void ddlActionType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    long templateID = dal.GetAVEventActionTypeList().Find(x => x.ID == Convert.ToInt64(ddlActionType.SelectedValue)).TemplateTypeID;
        //    //ddlActionTemplate.DataSource = dal.GetAVTemplateList(templateID);
        //    ddlActionTemplate.DataTextField = "Name";
        //    ddlActionTemplate.DataValueField = "ID";
        //    ddlActionTemplate.DataBind();
        //    if ((EventActionType)Convert.ToInt64(ddlActionType.SelectedValue) == EventActionType.IssuePrize)
        //    {
        //        ddlAction.DataSource = dal.GetAVPrizeActionList();
        //        pnlPrize.Visible = true;
        //    }
        //    else
        //    {
        //        ddlAction.DataSource = dal.GetAVEmailActionList();
        //        pnlPrize.Visible = false;
        //    }
        //    ddlAction.DataTextField = "Name";
        //    ddlAction.DataValueField = "ID";
        //    ddlAction.DataBind();
        //}
        //protected void btnEVActionEdit_Click(object sender, ImageClickEventArgs e)
        //{
        //    if (hidEventID.Value != "")
        //    {
        //        AVEvent _ev = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value));
        //        ImageButton btnEdit = sender as ImageButton;
        //        GridViewRow row = (GridViewRow)btnEdit.NamingContainer;
        //        hidEVActionID.Value = row.Cells[0].Text;
        //        AVEventAction one = _ev.EventActionList.Find(x => x.ID == Convert.ToInt64(hidEVActionID.Value));
        //        ddlActionType.SelectedValue = Convert.ToInt64(one.ActionType).ToString();
        //        ddlActionType_SelectedIndexChanged(null, null);
        //        if (one.ActionType == EventActionType.IssuePrize)
        //        {
        //            ddlAction.SelectedValue = one.ActionPrize.PrizeActionID.ToString();
        //            ddlActionTemplate.SelectedValue = one.ActionPrize.TemplateID.ToString();
        //            pnlPrize.Visible = true;
        //            chkPrintForm.Checked = one.ActionPrize.PrizePrint;
        //            txtRedeemed.Text = one.ActionPrize.RedeemedMessage;
        //            txtNotRedeemed.Text = one.ActionPrize.RedeemedFailedMessage;
        //        }
        //        else
        //        {
        //            ddlAction.SelectedValue = one.ActionEmail.EmailActionID.ToString();
        //            ddlActionTemplate.SelectedValue = one.ActionEmail.TemplateID.ToString();
        //            pnlPrize.Visible = false;
        //            chkPrintForm.Checked = true;
        //            txtRedeemed.Text = "";
        //            txtNotRedeemed.Text = "";
        //        }
        //        wdwAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //        wdwAction.Visible = true;
        //    }
        //}
        //protected void btnEVActionDelete_Click(object sender, ImageClickEventArgs e)
        //{
        //    if (hidEventID.Value != "")
        //    {
        //        AVEvent _ev = _av.AVEvents.Find(x => x.ID == Convert.ToInt64(hidEventID.Value));
        //        ImageButton btnClicked = sender as ImageButton;
        //        GridViewRow row = (GridViewRow)btnClicked.NamingContainer;
        //        hidEVCriteriaID.Value = row.Cells[0].Text;
        //        AVEventAction one = _ev.EventActionList.Find(x => x.ID == Convert.ToInt64(hidEVCriteriaID.Value));
        //        one.Active = false;
        //        one.update = true;
        //        _ev.update = true;
        //        BindEVAction();
        //    }
        //}
        //#endregion

        //#region UI Events for Save, Add New
        //protected void btnAddEvent_Click(object sender, ImageClickEventArgs e)
        //{
        //    if (pnlEVSchedule.Enabled && !SaveCurrentEvent())
        //    {
        //        return;
        //    }

        //    AVEvent one = dal.NewEvent();
        //    one.Name = "New Event";
        //    _av.AVEvents.Add(one);
        //    SaveAV();
        //    BindEvent();

        //    DisplayEvent(one.ID.ToString());
        //    //btnEventSchedule_Click(null, null);
        //    pnlEVSchedule.Enabled = true;
        //}
        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    if (lstEvent.SelectedIndex != -1 && txtEventName.Text == "")
        //    {
        //        ShowPOPMessage("You cannot save an empty event");
        //    }
        //    else
        //    {
        //        string evName = txtEventName.Text;
        //        if (!SaveCurrentAchiever()) return;
        //        DisplayArchiever();
        //        AVEvent oneEvent = _av.AVEvents.Find(x => x.Name == evName);
        //        if (oneEvent != null)
        //        {
        //            lstEvent.SelectedValue = oneEvent.ID.ToString();
        //            lstEvent_SelectedIndexChanged(null, null);
        //        }
        //        lblMessage.Text = "Achiever Saved!";
        //        hidAVChanged.Value = "NO";
        //    }
        //}
        //protected void btnCancel_Click(object sender, EventArgs e)
        //{
        //    _av = dal.GetAchiever(Convert.ToInt64(hidAchieverID.Value));
        //    SaveAV();
        //    DisplayArchiever();
        //}
        //protected void ddlPeriod_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DisplayPanel();
        //}
        //protected void ddlFrequency_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DisplayPanel();
        //}
        //protected void lstEvent_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string selectedvalue = lstEvent.SelectedValue;
        //    if (hidEventID.Value != "" || txtEventName.Text != "")
        //    {

        //        if (!ValidEV())
        //        {
        //            if (hidEventID.Value == "")
        //            {
        //                lstEvent.SelectedIndex = -1;
        //            }
        //            else
        //            {
        //                lstEvent.SelectedValue = hidEventID.Value;
        //            }
        //            return;
        //        }
        //        SaveCurrentEvent();
        //    }
        //    DisplayEvent(selectedvalue);
        //}
        //protected void rbEachSelected_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DisplayPanel();
        //}
        //#endregion

        //#region UI Events for Switching Display
        //protected void btnAVSchedule_Click(object sender, EventArgs e)
        //{
        //    hidAVPanel.Value = "Schedule";
        //    DisplayPanel();
        //}

        //protected void btnAVCriteria_Click(object sender, EventArgs e)
        //{
        //    hidAVPanel.Value = "Criteria";
        //    DisplayPanel();
        //}

        //protected void btnAVConfiguration_Click(object sender, EventArgs e)
        //{
        //    hidAVPanel.Value = "Config";
        //    DisplayPanel();
        //}

        //protected void btnEventSchedule_Click(object sender, EventArgs e)
        //{

        //    hidEVPanel.Value = "Schedule";
        //    DisplayPanel();
        //}

        //protected void btnEventList_Click(object sender, EventArgs e)
        //{
        //    if (hidEventID.Value == "")
        //    {
        //        ShowPOPMessage("You need to save the event or select an event first!");
        //    }
        //    else
        //    {
        //        hidEVPanel.Value = "List";
        //        DisplayPanel();
        //    }
        //}

        //protected void btnActionCriteria_Click(object sender, EventArgs e)
        //{
        //    if (hidEventID.Value == "")
        //    {
        //        ShowPOPMessage("You need to save the event or select an event first!");
        //    }
        //    else
        //    {
        //        hidEVPanel.Value = "Criteria";
        //        DisplayPanel();
        //    }
        //}

        //protected void btnAction_Click(object sender, EventArgs e)
        //{
        //    if (hidEventID.Value == "")
        //    {
        //        ShowPOPMessage("You need to save the event or select an event first!");
        //    }
        //    else
        //    {
        //        hidEVPanel.Value = "Action";
        //        DisplayPanel();
        //    }
        //}

        //private void DisplayPanel()
        //{
        //    if (hidDebug.Value == "")
        //    {
        //        if (btnAVSchedule.CssClass.Contains("bg-color"))
        //            btnAVSchedule.RemoveCssClass("bg-color");
        //        if (btnAVCriteria.CssClass.Contains("bg-color"))
        //            btnAVCriteria.RemoveCssClass("bg-color");
        //        if (btnAVConfiguration.CssClass.Contains("bg-color"))
        //            btnAVConfiguration.RemoveCssClass("bg-color");

        //        switch (hidAVPanel.Value)
        //        {
        //            case "Schedule":
        //                pnlAVSchedule.Visible = true;
        //                pnlAVCriteria.Visible = false;
        //                pnlAVConfiguration.Visible = false;
        //                btnAVSchedule.AddCssClass("bg-color");
        //                break;
        //            case "Criteria":
        //                pnlAVSchedule.Visible = false;
        //                pnlAVCriteria.Visible = true;
        //                pnlAVConfiguration.Visible = false;
        //                btnAVCriteria.AddCssClass("bg-color");
        //                break;
        //            case "Config":
        //                pnlAVSchedule.Visible = false;
        //                pnlAVCriteria.Visible = false;
        //                pnlAVConfiguration.Visible = true;
        //                btnAVConfiguration.AddCssClass("bg-color");
        //                break;
        //        }


        //        if (btnEventSchedule.CssClass.Contains("bg-color"))
        //            btnEventSchedule.RemoveCssClass("bg-color");
        //        if (btnEventList.CssClass.Contains("bg-color"))
        //            btnEventList.RemoveCssClass("bg-color");
        //        if (btnActionCriteria.CssClass.Contains("bg-color"))
        //            btnActionCriteria.RemoveCssClass("bg-color");
        //        if (btnAction.CssClass.Contains("bg-color"))
        //            btnAction.RemoveCssClass("bg-color");

        //        switch (hidEVPanel.Value)
        //        {
        //            case "Schedule":
        //                pnlEVSchedule.Visible = true;
        //                pnlEVList.Visible = false;
        //                pnlEVCriteria.Visible = false;
        //                pnlEVAction.Visible = false;
        //                btnEventSchedule.AddCssClass("bg-color");
        //                break;
        //            case "List":
        //                pnlEVSchedule.Visible = false;
        //                pnlEVList.Visible = true;
        //                pnlEVCriteria.Visible = false;
        //                pnlEVAction.Visible = false;
        //                btnEventList.AddCssClass("bg-color");
        //                break;
        //            case "Criteria":
        //                pnlEVSchedule.Visible = false;
        //                pnlEVList.Visible = false;
        //                pnlEVCriteria.Visible = true;
        //                pnlEVAction.Visible = false;
        //                btnActionCriteria.AddCssClass("bg-color");
        //                break;
        //            case "Action":
        //                pnlEVSchedule.Visible = false;
        //                pnlEVList.Visible = false;
        //                pnlEVCriteria.Visible = false;
        //                pnlEVAction.Visible = true;
        //                btnAction.AddCssClass("bg-color");
        //                break;
        //        }
        //        if (ddlPeriod.SelectedValue == Convert.ToInt64(EventScheduleType.Fixed).ToString())
        //        {
        //            pnlFixed.Visible = true;
        //            pnlDaily.Visible = false;
        //            pnlWeekly.Visible = false;
        //            pnlMonthly.Visible = false;
        //            lblFrequency.Visible = false;
        //            ddlFrequency.Visible = false;
        //        }
        //        else
        //        {
        //            lblFrequency.Visible = true;
        //            ddlFrequency.Visible = true;
        //            switch ((EventScheduleFrequencyType)Convert.ToInt64(ddlFrequency.SelectedValue))
        //            {
        //                case EventScheduleFrequencyType.Daily:
        //                    pnlFixed.Visible = false;
        //                    pnlDaily.Visible = true;
        //                    pnlWeekly.Visible = false;
        //                    pnlMonthly.Visible = false;
        //                    break;
        //                case EventScheduleFrequencyType.Weekly:
        //                    pnlFixed.Visible = false;
        //                    pnlDaily.Visible = false;
        //                    pnlWeekly.Visible = true;
        //                    pnlMonthly.Visible = false;
        //                    break;
        //                case EventScheduleFrequencyType.Monthly:
        //                    pnlFixed.Visible = false;
        //                    pnlDaily.Visible = false;
        //                    pnlWeekly.Visible = false;
        //                    pnlMonthly.Visible = true;
        //                    break;
        //            }
        //        }
        //        if (rbEachSelected.SelectedValue == "True")
        //        {
        //            pnlMonthlyEach.Visible = true;
        //            pnlMonthlyEvery.Visible = false;
        //        }
        //        else
        //        {
        //            pnlMonthlyEach.Visible = false;
        //            pnlMonthlyEvery.Visible = true;
        //        }

        //        if (hidEventID.Value == "" && txtEventName.Text == "")
        //        {
        //            pnlEVSchedule.Enabled = false;
        //            //pnlEVList.Enabled = false;
        //            ReadOnlyEvList(true);
        //            pnlEVCriteria.Enabled = false;
        //            pnlEVAction.Enabled = false;
        //        }
        //        else
        //        {
        //            if (hidReadOnly.Value != "1")
        //            {
        //                pnlEVSchedule.Enabled = true;
        //                //pnlEVList.Enabled = true;
        //                pnlEVCriteria.Enabled = true;
        //                pnlEVAction.Enabled = true;
        //            }
        //        }
        //        ATI.Loyalty.Doorman.Common.Utility.DisplayTime(txtDailyToTime);
        //        ATI.Loyalty.Doorman.Common.Utility.DisplayTime(txtDailyFromTime);
        //        ATI.Loyalty.Doorman.Common.Utility.DisplayTime(txtAVToTime);
        //        ATI.Loyalty.Doorman.Common.Utility.DisplayTime(txtAVFromTime);
        //        ATI.Loyalty.Doorman.Common.Utility.DisplayTime(txtFixedFromTime);
        //        ATI.Loyalty.Doorman.Common.Utility.DisplayTime(txtFixedToTime);
        //        ATI.Loyalty.Doorman.Common.Utility.DisplayTime(txtMonthlyToTime);
        //        ATI.Loyalty.Doorman.Common.Utility.DisplayTime(txtMonthlyFromTime);
        //        ATI.Loyalty.Doorman.Common.Utility.DisplayTime(txtWeeklyFromTime);
        //        ATI.Loyalty.Doorman.Common.Utility.DisplayTime(txtWeeklyToTime);
        //    }

        //}

        //private void CheckSecurity()
        //{
        //    if (hidReadOnly.Value=="1")
        //    {
        //        btnSave.Visible = false;
        //        btnCancel.Visible = false;
        //        btnAddAVCriteria.Visible = false;
        //        btnAddEVAction.Visible = false;
        //        btnAddEVCriteria.Visible = false;
        //        btnAddEvent.Visible = false;
        //        pnlAVSchedule.Enabled = false;
        //        pnlAVConfiguration.Enabled = false;
        //        pnlEVSchedule.Enabled = false;
        //        //pnlEVList.Enabled = false;
        //        ReadOnlyEvList(true);
        //        grdAVCriteria.Columns[4].Visible = false;
        //        grdEVAction.Columns[3].Visible = false;
        //        grdEVCriteria.Columns[4].Visible = false;
        //    }
        //}
        //#endregion

        //#region POPMessage
        //private void ShowPOPMessage(string one)
        //{
        //    lblPOPMessgae.Text = one;
        //    wdwPOPMessage.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    wdwPOPMessage.Visible = true;
        //}
        //protected void btnPOPOK_Click(object sender, EventArgs e)
        //{
        //    wdwPOPMessage.Visible = false;
        //}
        //#endregion

        //#region UI Event for Return to List
        //protected void btnReturnToList_Click(object sender, EventArgs e)
        //{
        //    if (hidReadOnly.Value != "1" && hidAVChanged.Value == "YES")
        //    {
        //        wdwPOPSave.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //        wdwPOPSave.Visible = true;
        //    }
        //    else
        //    {
        //        Response.Redirect("ManageAchieverList.aspx");
        //    }
        //}

        //protected void btnPOPSaveYes_Click(object sender, EventArgs e)
        //{
        //    if (!SaveCurrentAchiever())
        //    {
        //        wdwPOPSave.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        //        wdwPOPSave.Visible = false;
        //        return;
        //    }
        //    Response.Redirect("ManageAchieverList.aspx");
        //}

        //protected void btnPOPSaveNo_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect("ManageAchieverList.aspx");
        //}
        //#endregion


    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using System.Globalization;
using ATI.Loyalty.WebApp.Utitlity;

namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class ucViewEventScheduleSeries : System.Web.UI.UserControl
    {
        private SessionInfo _objSessionInfo = new SessionInfo();
        private List<EventTypeDetail> cachedEventTypeList = null;
        EventManagementDal manageEventDAL = new EventManagementDal();
        private GroupPermissionInfo _groupPermission = null;

        public long DaysEnabled
        {
            // 1 : Weekly, 2 : Monthly, 3 : Yearly.
            get { return (long)ViewState["DaysEnabled"]; }
            set { ViewState["DaysEnabled"] = value; }
        }
        public long MasterEventId
        {
            get { return (long)ViewState["MasterEventId"]; }
            set { ViewState["MasterEventId"] = value; }
        }
        public long EventId
        {
            get { return (long)ViewState["EventId"]; }
            set { ViewState["EventId"] = value; }
        }

        public DataSet DsEventSchedule
        {
            get { return ViewState["dsEventSchedule"] != null ? (DataSet)ViewState["dsEventSchedule"] : new DataSet(); }
            set { ViewState["dsEventSchedule"] = value; }
        }


        public long OfferSearchId
        {
            get
            {
                if (ViewState["OfferSearchID"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(ViewState["OfferSearchID"])))
                    return (long)ViewState["OfferSearchID"];
                else
                    return 0;
            }
            set { ViewState["OfferSearchID"] = value; }
        }

        public long EventScheduleID
        {
            get
            {
                if (ViewState["EventScheduleID"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(ViewState["EventScheduleID"])))
                    return (long)ViewState["EventScheduleID"];
                else
                    return 0;
            }
            set { ViewState["EventScheduleID"] = value; }
        }

        public TextBox BlockOfferName { get { return this.ucEventBlock.BlockOffer; } }
        public long BlockOfferID { get { return this.ucEventBlock.BlockOfferSearchId; } set { this.ucEventBlock.BlockOfferSearchId = value; } }

        public TextBox OfferName { get { return txtOffer; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] != null)
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (Session["GROUPPERMISSIONS"] != null)
                    _groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                btnSaveSchedule.Enabled = _groupPermission.EBM_EVENTSCHEDULEEDIT;
                btnEdit.Disabled = !_groupPermission.EBM_EVENTSERIESEDIT;

                if (!IsPostBack)
                {
                    if (Request.QueryString["MasterEventId"] != null)
                    {
                        MasterEventId = Convert.ToInt64(Request.QueryString["MasterEventId"]);
                    }

                    if (Request.QueryString["EventId"] != null)
                    {
                        EventId = Convert.ToInt64(Request.QueryString["EventId"]);
                    }
                    var objEntity = new EventTypeDetail();
                    objEntity.Active = true;
                    cachedEventTypeList = manageEventDAL.GetAllEventTypeList(objEntity);
                    BindEventTypeList(cachedEventTypeList);
                    LoadPropertyData();
                    BindMasterData();
                    //BindControlls(EventScheduleID);

                }
                BindData();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "EVTEventScheduleAdd", ex.Message);
            }
        }

        public void BindControlls(long EventID)
        {
            try
            {
                Event objEvent = new EventManagementDal().GetEventDetails(EventID);
                if (objEvent != null)
                {
                    if (objEvent.OfferlevelID != 2)
                        btnScheduleAddOffer.Enabled = false;
                    else
                        btnScheduleAddOffer.Enabled = true;
                    txtOffer.Text = Convert.ToString(objEvent.OfferName);
                    OfferSearchId = Convert.ToInt64(objEvent.OfferID);
                    DaysEnabled = objEvent.RecurranceType;
                    if (DaysEnabled == 1)
                        dvScheduleWeekly.Visible = true;
                    else if (DaysEnabled == 2)
                        dvScheduleMonthly.Visible = true;
                    else if (DaysEnabled == 3)
                        dvScheduleYearly.Visible = true;

                    txtScheduleMasterEventName.Text = objEvent.MasterEventName;
                    txtScheduleMasterEventCode.Text = objEvent.EventCode;
                    txtScheduleEventName.Text = objEvent.EventName;
                    chkIsEventActive.Checked = (bool)objEvent.Active;
                    chkIsEventActive.Enabled = (bool)objEvent.Active;
                    ddlScheduleEventType.SelectedValue = Convert.ToString(objEvent.EventTypeID);
                    txtScheduleHost.Text = Convert.ToString(objEvent.HostName);
                    lbScheduleProperty.SelectedValue = Convert.ToString(objEvent.PropertyID);
                    txtScheduleDescription.Text = Convert.ToString(objEvent.EventDesc);
                    txtScheduleRecurNights.Text = Convert.ToString(objEvent.RecurranceNumberOfNights);

                    chkLstScheduleWekDays.Items.Clear();
                    chkLstScheduleWekDays.Items.Add(new ListItem { Text = "Monday", Value = "1", Selected = Convert.ToBoolean(objEvent.Monday) });
                    chkLstScheduleWekDays.Items.Add(new ListItem { Text = "Tuesday", Value = "2", Selected = Convert.ToBoolean(objEvent.Tuesday) });
                    chkLstScheduleWekDays.Items.Add(new ListItem { Text = "Wednesday", Value = "3", Selected = Convert.ToBoolean(objEvent.Wednesday) });
                    chkLstScheduleWekDays.Items.Add(new ListItem { Text = "Thursday", Value = "4", Selected = Convert.ToBoolean(objEvent.Thursday) });
                    chkLstScheduleWekDays.Items.Add(new ListItem { Text = "Friday", Value = "5", Selected = Convert.ToBoolean(objEvent.Friday) });
                    chkLstScheduleWekDays.Items.Add(new ListItem { Text = "Saturday", Value = "6", Selected = Convert.ToBoolean(objEvent.Saturday) });
                    chkLstScheduleWekDays.Items.Add(new ListItem { Text = "Sunday", Value = "7", Selected = Convert.ToBoolean(objEvent.Sunday) });

                    if (objEvent.RecurranceStartDate != DateTime.MinValue)
                        txtScheduleRecurStartDate.Text = Convert.ToString(Convert.ToDateTime(objEvent.RecurranceStartDate).ToString("MM/dd/yyyy"));
                    if (objEvent.RecurranceOccurances != 0)
                    {
                        rdBtnScheduleRecurOccurrences.Checked = true;
                        txtScheduleRecurOccurrences.Text = Convert.ToString(objEvent.RecurranceOccurances);
                    }
                    else if (objEvent.RecurranceEndDate != DateTime.MinValue)
                    {
                        txtScheduleRecurEndDate.Text = Convert.ToString(Convert.ToDateTime(objEvent.RecurranceEndDate).ToString("MM/dd/yyyy"));
                        rdBtnScheduleRecurEndBy.Checked = true;
                    }
                    
                    if (objEvent.RecurranceStartTime != "")
                        txtScheduleRecurStartTime.Text = Convert.ToString(Convert.ToDateTime(objEvent.RecurranceStartTime).ToShortTimeString());
                    if (objEvent.RecurranceEndTime != "")
                        txtScheduleRecurEndTime.Text = Convert.ToString(Convert.ToDateTime(objEvent.RecurranceEndTime).ToShortTimeString());
                    if (objEvent.DayOfMonth != 0)
                        ddlScheduleDaysOfMonth.SelectedValue = Convert.ToString(objEvent.DayOfMonth);
                    if (objEvent.YearlyMonth != 0)
                        ddlScheduleMonthsOfYear.SelectedValue = Convert.ToString(objEvent.YearlyMonth);
                    if (objEvent.YearlyDay != 0)
                        ddlScheduleDaysOfMonthOfYear.SelectedValue = Convert.ToString(objEvent.YearlyDay);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindControlls", "EVTEventScheduleAdd", ex.Message);

            }
        }

        protected void btnSaveSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Validation()) return;
                long result = 0;
                result = UpdateSchedule();  // To update on uc_x_event table.
                if (result > 0)
                {
                    long eventId = EventId;
                    if (hdnIsEdit.Value == "1")
                    {
                        result = UpdateScheduleRecurrance(eventId); // To update on uc_x_eventSchedule table.
                    }
                    if (result > 0)
                        Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + Convert.ToString(Request.QueryString["MasterEventId"]) + "&ScheduleAddSuccess", false);
                }
                else
                    Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + Convert.ToString(Request.QueryString["MasterEventId"]) + "&ScheduleAddSuccess", false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSaveSchedule_Click", "EVTEventScheduleAdd", ex.Message);
            }
        }

        private long UpdateSchedule()
        {
            var dt = new DateTime();
            Event eventschedule = new EventManagementDal().GetEventDetails(EventId);

            eventschedule.EventID = EventId;
            eventschedule.EventMasterID = MasterEventId;
            eventschedule.EventName = txtScheduleEventName.Text == "" ? null : txtScheduleEventName.Text;
            eventschedule.EventDesc = txtScheduleDescription.Text == "" ? null : txtScheduleDescription.Text;
            eventschedule.EventCode = txtScheduleMasterEventCode.Text == "" ? null : txtScheduleMasterEventCode.Text;
            eventschedule.EventTypeID =
                ddlScheduleEventType.SelectedValue == "-1"
                    ? (long?)null
                    : Convert.ToInt64(ddlScheduleEventType.SelectedValue);
            eventschedule.Active = Convert.ToBoolean(chkIsEventActive.Checked);
            eventschedule.PropertyID = Convert.ToInt64(lbScheduleProperty.SelectedValue);
            eventschedule.HostName = txtScheduleHost.Text == "" ? null : txtScheduleHost.Text;
            eventschedule.OfferID = txtOffer.Text == "" ? (long?)null : Convert.ToInt64(OfferSearchId.ToString());
            eventschedule.Active = chkIsEventActive.Checked;
            eventschedule.IsScheduleChanged = hdnIsEdit.Value == "1" ? true : false;

            if (eventschedule.IsScheduleChanged)
            {
                if (DaysEnabled == 1)
                {
                    foreach (ListItem lst in chkLstScheduleWekDays.Items)
                    {
                        if (lst.Selected == true)
                        {
                            if (lst.Value == "1")
                                eventschedule.Monday = lst.Value == "1" ? true : false;
                            if (lst.Value == "2")
                                eventschedule.Tuesday = lst.Value == "2" ? true : false;
                            if (lst.Value == "3")
                                eventschedule.Wednesday = lst.Value == "3" ? true : false;
                            if (lst.Value == "4")
                                eventschedule.Thursday = lst.Value == "4" ? true : false;
                            if (lst.Value == "5")
                                eventschedule.Friday = lst.Value == "5" ? true : false;
                            if (lst.Value == "6")
                                eventschedule.Saturday = lst.Value == "6" ? true : false;
                            if (lst.Value == "7")
                                eventschedule.Sunday = lst.Value == "7" ? true : false;
                        }
                    }
                }
                if (DaysEnabled == 2)
                {
                    eventschedule.DayOfMonth = Convert.ToInt32(ddlScheduleDaysOfMonth.SelectedValue);
                }
                if (DaysEnabled == 3)
                {
                    eventschedule.YearlyMonth = Convert.ToInt32(ddlScheduleMonthsOfYear.SelectedValue);
                    eventschedule.YearlyDay = Convert.ToInt32(ddlScheduleDaysOfMonthOfYear.SelectedValue);
                }
                else
                {
                    eventschedule.YearlyMonth = null;
                    eventschedule.YearlyDay = null;
                }


                if (DateTime.TryParse(txtScheduleRecurStartDate.Text, out dt))
                    eventschedule.RecurranceStartDate = Convert.ToDateTime(txtScheduleRecurStartDate.Text);
                else
                    eventschedule.RecurranceStartDate = null;

                if (rdBtnScheduleRecurEndBy.Checked)
                {
                    if (DateTime.TryParse(txtScheduleRecurEndDate.Text, out dt))
                        eventschedule.RecurranceEndDate = Convert.ToDateTime(txtScheduleRecurEndDate.Text);
                    else
                        eventschedule.RecurranceEndDate = null;
                }

                if (rdBtnScheduleRecurOccurrences.Checked)
                {
                    eventschedule.RecurranceOccurances = txtScheduleRecurOccurrences.Text == "" ? (int?)null : Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                }

                try
                {
                    eventschedule.RecurranceStartTime = Convert.ToString(txtScheduleRecurStartTime.Text);
                }
                catch
                {
                    eventschedule.RecurranceOccurances = Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                    if (DateTime.TryParse(txtScheduleRecurStartTime.Text, out dt))
                        eventschedule.RecurranceStartTime = Convert.ToString(txtScheduleRecurStartTime.Text);
                    else
                        eventschedule.RecurranceStartTime = null;
                }
                try
                {
                    eventschedule.RecurranceEndTime = Convert.ToString(txtScheduleRecurEndTime.Text);
                }
                catch
                {
                    if (DateTime.TryParse(txtScheduleRecurEndTime.Text, out dt))
                        eventschedule.RecurranceEndTime = Convert.ToString(txtScheduleRecurEndTime.Text);
                    else
                        eventschedule.RecurranceEndTime = "11:59 PM";
                }
                eventschedule.RecurranceNumberOfNights = txtScheduleRecurNights.Text == "" ? (int?)null : Convert.ToInt32(txtScheduleRecurNights.Text);
            }
            eventschedule.UpdatedBy = _objSessionInfo.LoginName;

            long result = new EventManagementDal().UpdateEventDetails(eventschedule);
            return result;
        }

        #region Recurring functionality

        private long UpdateScheduleRecurrance(long eventId)
        {
            var lstEventSchedules = new List<EventSchedules>();
            long result = 0;

            if (DaysEnabled == 1)
            {
                lstEventSchedules = IsWeeklyChecked();
            }
            else if (DaysEnabled == 2)
            {
                lstEventSchedules = IsMonthlyChecked();
            }
            else if (DaysEnabled == 3)
            {
                lstEventSchedules = IsYearlyChecked();
            }
            foreach (EventSchedules eventSchedules in lstEventSchedules)
            {
                eventSchedules.EventID = eventId;
                eventSchedules.UpdatedBy = _objSessionInfo.LoginName;
                result = new EventManagementDal().UpdateEventScheduleDetails(eventSchedules);
            }
            return result;
        }

        public List<EventSchedules> IsWeeklyChecked()
        {
            var lstEventSchedules = new List<EventSchedules>();

            DateTime startDate = txtScheduleRecurStartDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurStartDate.Text); //Convert.ToDateTime(txtScheduleRecurStartDate.Text);
            DateTime endDate = txtScheduleRecurEndDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurEndDate.Text);

            if (rdBtnScheduleRecurOccurrences.Checked)
            {
                var countOccur = Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                endDate = startDate.AddDays(countOccur * 7);
            }
            else
            {
                endDate = txtScheduleRecurEndDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurEndDate.Text); //Convert.ToDateTime(txtScheduleRecurEndDate.Text);
            }

            TimeSpan diff = new TimeSpan();
            diff = endDate - startDate;

            int days = diff.Days;
            for (var i = 0; i <= days; i++)
            {
                EventSchedules eventSchedules = new EventSchedules();
                var testDate = startDate.AddDays(i);
                string tme = txtScheduleRecurStartTime.Text;
                DateTime availableScheduleStartDateTime = DateTime.Parse(testDate.Date.ToShortDateString() + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                string endTme = txtScheduleRecurEndTime.Text;
                DateTime availableScheduleEndDateTime = DateTime.Parse(testDate.Date.ToShortDateString() + ' ' + endTme, CultureInfo.InvariantCulture, DateTimeStyles.None);

                switch (testDate.DayOfWeek)
                {

                    case DayOfWeek.Monday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Monday") != null)
                        {
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Tuesday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Tuesday") != null)
                        {
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Wednesday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Wednesday") != null)
                        {
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Thursday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Thursday") != null)
                        {
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Friday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Friday") != null)
                        {
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Saturday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Saturday") != null)
                        {
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Sunday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Sunday") != null)
                        {
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                }
            }
            return lstEventSchedules;
        }

        public List<EventSchedules> IsMonthlyChecked()
        {
            List<EventSchedules> lstEventSchedules = new List<EventSchedules>();

            DateTime startDate = txtScheduleRecurStartDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurStartDate.Text); //Convert.ToDateTime(txtScheduleRecurStartDate.Text);
            DateTime endDate = txtScheduleRecurEndDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurEndDate.Text);

            if (rdBtnScheduleRecurOccurrences.Checked)
            {
                var countOccur = Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                endDate = startDate.AddMonths(countOccur);
            }
            else
            {
                endDate = txtScheduleRecurEndDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurEndDate.Text); //Convert.ToDateTime(txtScheduleRecurEndDate.Text);
            }

            TimeSpan diff = new TimeSpan();
            diff = endDate - startDate;
            int dayOfMonth = Convert.ToInt32(ddlScheduleDaysOfMonth.SelectedValue);
            int days = diff.Days;
            for (var i = 0; i <= days; i++)
            {
                EventSchedules eventSchedules = new EventSchedules();
                var testDate = startDate.AddDays(i);
                string tme = txtScheduleRecurStartTime.Text;
                DateTime availableScheduleStartDateTime = DateTime.Parse(testDate.Date.ToShortDateString() + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);

                string endTme = txtScheduleRecurEndTime.Text;
                DateTime availableScheduleEndDateTime = DateTime.Parse(testDate.Date.ToShortDateString() + ' ' + endTme, CultureInfo.InvariantCulture, DateTimeStyles.None);

                if (testDate.Day == dayOfMonth)
                {
                    eventSchedules.StartDateTime = availableScheduleStartDateTime;
                    eventSchedules.EndDateTime = availableScheduleEndDateTime;
                    lstEventSchedules.Add(eventSchedules);
                }
            }
            return lstEventSchedules;
        }

        public List<EventSchedules> IsYearlyChecked()
        {
            List<EventSchedules> lstEventSchedules = new List<EventSchedules>();

            DateTime startDate = txtScheduleRecurStartDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurStartDate.Text); //Convert.ToDateTime(txtScheduleRecurStartDate.Text);
            DateTime endDate = txtScheduleRecurEndDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurEndDate.Text);

            int dayOfMonth = Convert.ToInt32(ddlScheduleDaysOfMonthOfYear.SelectedValue); ;
            int month = Convert.ToInt32(ddlScheduleMonthsOfYear.SelectedValue);

            if (rdBtnScheduleRecurOccurrences.Checked)
            {
                var countOccur = Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                endDate = startDate.AddYears(countOccur);
            }
            else
            {
                endDate = txtScheduleRecurEndDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurEndDate.Text);// Convert.ToDateTime(txtScheduleRecurEndDate.Text);
            }

            TimeSpan diff = endDate - startDate;
            int days = diff.Days;
            for (var i = 0; i <= days; i++)
            {
                EventSchedules eventSchedules = new EventSchedules();
                var testDate = startDate.AddDays(i);

                string tme = txtScheduleRecurStartTime.Text;
                DateTime availableScheduleStartDateTime = DateTime.Parse(testDate.Date.ToShortDateString() + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);

                string endTme = txtScheduleRecurEndTime.Text;
                DateTime availableScheduleEndDateTime = DateTime.Parse(testDate.Date.ToShortDateString() + ' ' + endTme, CultureInfo.InvariantCulture, DateTimeStyles.None);

                if (testDate.Month == month)
                {
                    if (testDate.Day == dayOfMonth)
                    {
                        eventSchedules.StartDateTime = availableScheduleStartDateTime;
                        eventSchedules.EndDateTime = availableScheduleEndDateTime;
                        lstEventSchedules.Add(eventSchedules);
                    }
                }
            }
            return lstEventSchedules;

        }

        private bool Validation()
        {
            if (FormValidator.IsRequired(txtScheduleEventName, lblMessage, "Event Name")) return false;

            if (ddlScheduleEventType.SelectedValue == "Select")
            {
                lblMessage.Text = "Event Type Is Required";
                return false;
            }
            if (lbScheduleProperty.SelectedValue == "Select")
            {
                lblMessage.Text = "Property Is Required";
                return false;
            }
            if (txtScheduleRecurStartDate.Text == "")
            {
                if (hdnIsEdit.Value == "1")
                {
                    lblMessage.Text = "Start Date Is Required";
                    return false;
                }
            }
            return true;
        }

        #endregion

        protected void btnCancelSchedule_Click(object sender, EventArgs e)
        {
            Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + Convert.ToString(MasterEventId), false);
        }

        private void BindEventTypeList(List<EventTypeDetail> eventTypeList)
        {
            ddlScheduleEventType.DataSource = eventTypeList;
            ddlScheduleEventType.DataTextField = "EventTypeName";
            ddlScheduleEventType.DataValueField = "EventTypeID";
            ddlScheduleEventType.DataBind();
        }

        private void LoadPropertyData()
        {
            try
            {
                var propertyIds = Session["AssignedProperties"];
                var dsProperties = manageEventDAL.GetEventGroupProperty(propertyIds.ToString());
                if (dsProperties != null && dsProperties.Tables != null && dsProperties.Tables.Count > 0)
                {
                    DataRow selectRow = dsProperties.Tables[0].NewRow();
                    selectRow["Name"] = "Select";
                    selectRow["PropertyID"] = "-1";
                    dsProperties.Tables[0].Rows.InsertAt(selectRow, 0);
                    lbScheduleProperty.DataSource = dsProperties.Tables[0];
                    lbScheduleProperty.DataTextField = "Name";
                    lbScheduleProperty.DataValueField = "PropertyID";
                    lbScheduleProperty.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadPropertyData", "EVTEventScheduleAdd", ex.Message);
            }
        }

        private void BindMasterData()
        {
            try
            {
                if (MasterEventId > 0)
                {
                    var dsMasterEventDetails = manageEventDAL.GetMasterEventDetailsByMasterEventId(MasterEventId, 0);
                    if (dsMasterEventDetails != null && dsMasterEventDetails.Tables[0].Rows.Count > 0)
                    {
                        txtScheduleMasterEventName.Text =
                            Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["MasterEventName"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["MasterEventName"]
                                : string.Empty);

                        txtScheduleMasterEventCode.Text =
                            Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["MasterEventCode"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["MasterEventCode"]
                                : string.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "EVTEventScheduleAdd", ex.Message);
            }
        }

        protected void btnScheduleAddOffer_Click(object sender, EventArgs e)
        {
            ucEventOfferSearch.Contorl = "ucViewEventScheduleSeries";
            ucEventOfferSearch.ResetControl();
            wdwOfferSearch.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        private void BindData()
        {
            try
            {
                if (EventId > 0)
                {
                    var dsMasterEventDetails = manageEventDAL.GetEventDetailsByMasterEventId(0, EventId);
                    if (dsMasterEventDetails != null)
                    {
                        var ds1 = new DataSet();
                        DataTable dt1 = dsMasterEventDetails.Tables[0].Copy();
                        DataTable dt2 = dsMasterEventDetails.Tables[1].Copy();
                        ds1.Tables.Add(dt1);
                        ds1.Tables.Add(dt2);
                        BindEventScheduleDataGrid(ds1);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "EVTManageEventsEdit", ex.Message);
            }
        }

        private void BindEventScheduleDataGrid(DataSet ds)
        {
            try
            {
                DsEventSchedule = ds.Copy();
                var dRelation = new DataRelation("ParentChild", ds.Tables[0].Columns["EventScheduleID"], ds.Tables[1].Columns["EventScheduleID"]);
                ds.Relations.Add(dRelation);
                ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["EventScheduleID"] };
                if (ds.Tables[0].Rows.Count > 0)
                {
                    whdgEventScheduleGrid.DataSource = ds;
                    whdgEventScheduleGrid.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "MasterEvent", ex.Message);
            }
        }

        protected void lnkEventName_Command(object sender, CommandEventArgs e)
        {
            var vals = e.CommandArgument.ToString().Split(';');
            if (vals != null)
                Response.Redirect("EVTManageOnetimeSchedule.aspx?EventScheduleID=" + vals[0], false);
        }

        protected void lnkBlockName_Command(object sender, CommandEventArgs e)
        {
            Response.Redirect("EVTViewBlock.aspx?EventScheduleBlockID=" + e.CommandArgument.ToString() + "&MasterEventId=" + MasterEventId, false);
        }

        public void CloseOfferPopUp()
        {
            wdwOfferSearch.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void imgbtnDelete_Command(object sender, CommandEventArgs e)
        {
            new EventManagementDal().UpdateEventScheduleBlock(new EventSheduleBlock { EventScheduleBlockID = Convert.ToInt64(e.CommandArgument), Active = false });
            var dsMasterEventDetails = manageEventDAL.GetEventDetailsByMasterEventId(MasterEventId, EventId);
            if (dsMasterEventDetails.Tables.Count > 1)
            {
                whdgEventScheduleGrid.DataSource = null;
                whdgEventScheduleGrid.DataBind();
                var ds1 = new DataSet();
                DataTable dt1 = dsMasterEventDetails.Tables[0].Copy();
                DataTable dt2 = dsMasterEventDetails.Tables[1].Copy();
                ds1.Tables.Add(dt1);
                ds1.Tables.Add(dt2);
                BindEventScheduleDataGrid(ds1);
            }
        }

        protected void imgbtnAddEventBlock_Command(object sender, CommandEventArgs e)
        {
            ucEventBlock.EventScheduleId = Convert.ToInt64(e.CommandArgument);
            ucEventBlock.BindEventScheduleByEventScheduleID();
            string header = "Event Block - New";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchEventEventScheduleSeriesPopUp", "LaunchEventEventScheduleSeriesPopUp('" + header + "');", true);
            pnlEventScheduleSeries.Update();
        }
        public void CloseBlockPopup()
        {
            //wdwEventBlock.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void whdgEventScheduleGrid_CellSelectionChanged(object sender, Infragistics.Web.UI.GridControls.SelectedCellEventArgs e)
        {
            try
            {
                if (e.CurrentSelectedCells[0].Column.Key == "EditItem")
                {
                    HiddenField hdnEventScheduleID = e.CurrentSelectedCells[0].Row.Items[7].FindControl("hdnEventScheduleID") as HiddenField;
                    ucEventBlock.EventScheduleId = Convert.ToInt64(hdnEventScheduleID.Value);
                    ucEventBlock.BindEventScheduleByEventScheduleID();
                    //wdwEventBlock.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                else if (e.CurrentSelectedCells.Count > 0)
                {
                    if (e.CurrentSelectedCells[0].Column.Key == "EventName")
                    {
                        HiddenField hdnEventScheduleID = e.CurrentSelectedCells[0].Row.Items[7].FindControl("hdnEventScheduleID") as HiddenField;
                        if ((hdnEventScheduleID.Value != null) && (hdnEventScheduleID.Value != "0"))
                        {
                            Response.Redirect("EVTManageOnetimeSchedule.aspx?EventScheduleID=" + hdnEventScheduleID.Value, false);
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whdgEventScheduleGrid_CellSelectionChanged", "Event", ex.Message);
            }
        }

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;
using System.Globalization;
using System.Web.UI;
using System.Data;

namespace ATI.Loyalty.WebApp
{
    public partial class EVTEventScheduleAdd : System.Web.UI.Page
    {
        private SessionInfo _objSessionInfo = new SessionInfo();
        readonly EventManagementDal _manageEventDal = new EventManagementDal();
        private GroupPermissionInfo _groupPermission = null;

        #region Variable Declaration
        public long MasterEventId
        {
            get { return (long)ViewState["MasterEventId"]; }
            set { ViewState["MasterEventId"] = value; }
        }

        public TextBox ScheduleAddOffer { get { return txtOffer; } }
        public TextBox ScheduleIntervalOffer { get { return txtScheduleIntervalOffer; } }
        public string ScheduleAddOfferId
        {
            get { return (string)ViewState["ScheduleAddOfferID"]; }
            set { ViewState["ScheduleAddOfferID"] = value; }
        }
        public string ScheduleIntervalOfferId
        {
            get { return (string)ViewState["ScheduleIntervalOfferId"]; }
            set { ViewState["ScheduleIntervalOfferId"] = value; }
        }
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] != null)
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (Session["GROUPPERMISSIONS"] != null)
                    _groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                if (!IsPostBack)
                {
                    MasterEventId = 0;

                    if (Request.QueryString["MasterEventId"] != null)
                    {
                        MasterEventId = Convert.ToInt64(Request.QueryString["MasterEventId"]);
                    }
                    BindEventTypeList();
                    LoadPropertyData();
                    BindMasterData();
                }
                IsRadioChecked();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "EVTEventScheduleAdd", ex.Message);
            }
        }
        #endregion

        #region Control Events
        protected void btnSaveSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Validation()) return;
                List<EventSchedules> lstEventSchedules = new List<EventSchedules>();
                if (rdBtnScheduleWeekly.Checked || rdBtnScheduleMonthly.Checked || rdBtnScheduleYearly.Checked)
                {
                    lstEventSchedules = GetScheduleRecurranceCount();
                    if (lstEventSchedules.Count == 0)
                    {
                        lblMessage.Text = "Atleast one occurrence should match to the defined date range.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    if (rdBtnScheduleRecurOccurrences.Checked)
                    {
                        var item = lstEventSchedules[lstEventSchedules.Count - 1];
                        hdnOccurEnddate.Value = Convert.ToString(item.EndDateTime);
                        if (FormValidator.ValidateDates(Convert.ToDateTime(item.EndDateTime), Convert.ToDateTime(hdnMasterEnddate.Value), lblMessage, "Schedule Occurrences should fall under Master Event Range.")) return;
                    }

                }
                long result = 0;
                result = SaveSchedule();
                if (result > 0)
                {
                    if (rdBtnScheduleWeekly.Checked || rdBtnScheduleMonthly.Checked || rdBtnScheduleYearly.Checked)
                    {
                        long eventId = result;
                        result = SaveScheduleRecurrance(lstEventSchedules, eventId);
                        if (result > 0)
                        {
                            lblMessage.Text = "Event Schedule inserted Successfully!";
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                            hdnError.Value = "Success";
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Event Schedule inserted Successfully!";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        hdnError.Value = "Success";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSaveSchedule_Click", "EVTEventScheduleAdd", ex.Message);
            }
        }

        protected void btnCancelSchedule_Click(object sender, EventArgs e)
        {
            Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + Convert.ToString(Request.QueryString["MasterEventId"]), false);
        }

        protected void btnScheduleAddOffer_Click(object sender, EventArgs e)
        {
            Session["Tag"] = "ScheduleAddOffer";
            ucEventOfferSearch.ResetControl();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "OfferSearchPopup", "OfferSearchPopup('Offer Search');", true);
            updPnlOfferSearch.Update();
        }

        protected void btnScheduleIntervalOffer_Click(object sender, EventArgs e)
        {
            Session["Tag"] = "ScheduleIntervalOffer";
            ucEventOfferSearch.ResetControl();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "OfferSearchPopup", "OfferSearchPopup('Offer Search');", true);
            updPnlOfferSearch.Update();
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnError.Value == "Success")
                {
                    Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + Convert.ToString(Request.QueryString["MasterEventId"]) + "&ScheduleAddSuccess", false);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "Close();", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnClose_Click", "EVTEventScheduleAdd", ex.Message);
            }
        }
        #endregion

        #region Custom Methods
        private long SaveSchedule()
        {
            long result = 0;
            var dt = new DateTime();
            var eventschedule = new Event
            {
                EventMasterID = MasterEventId,
                EventName = txtScheduleEventName.Text == "" ? null : txtScheduleEventName.Text,
                EventDesc = txtScheduleDescription.Text == "" ? null : txtScheduleDescription.Text,
                EventCode = txtScheduleMasterEventCode.Text == "" ? null : txtScheduleMasterEventCode.Text,
                EventTypeID =
                    ddlScheduleEventType.SelectedValue == "-1"
                        ? (long?)null
                        : Convert.ToInt64(ddlScheduleEventType.SelectedValue),
                Active = Convert.ToBoolean(chkIsEventActive.Checked),
                PropertyID = Convert.ToInt64(lbScheduleProperty.SelectedValue),
                HostName = txtScheduleHost.Text == "" ? null : txtScheduleHost.Text,
                OfferID = txtOffer.Text == "" ? (long?)null : Convert.ToInt64(ScheduleAddOfferId.ToString()),
                IsSpecificDate = rdbtnSpecificDate.Checked,
                IsWeekly = rdBtnScheduleWeekly.Checked,
                IsMonthly = rdBtnScheduleMonthly.Checked,
                IsYearly = rdBtnScheduleYearly.Checked
            };
            if (rdbtnSpecificDate.Checked)
            {
                if (DateTime.TryParse(txtScheduleStartDate.Text, out dt))
                {
                    string dte = txtScheduleStartDate.Text;
                    string tme = txtStartScheduletime.Text;
                    DateTime availableScheduleStartDateTime = DateTime.Parse(dte + ' ' + tme,
                        CultureInfo.InvariantCulture, DateTimeStyles.None);
                    eventschedule.StartDateTime = availableScheduleStartDateTime;
                }
                else
                {
                    eventschedule.StartDateTime = null;
                }
                if (DateTime.TryParse(txtScheduleEndDate.Text, out dt))
                {
                    string dte = txtScheduleEndDate.Text;
                    string tme = "";
                    if (String.IsNullOrEmpty(txtScheduleEndTime.Text))
                        tme = Convert.ToString("11:59 PM");
                    else
                        tme = txtScheduleEndTime.Text;
                    DateTime availableScheduleEndDateTime = DateTime.Parse(dte + ' ' + tme,
                        CultureInfo.InvariantCulture, DateTimeStyles.None);
                    eventschedule.EndDateTime = availableScheduleEndDateTime;
                }
                else
                {
                    eventschedule.EndDateTime = null;
                }
            }
            if (rdBtnScheduleWeekly.Checked)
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
            if (rdBtnScheduleMonthly.Checked)
            {
                eventschedule.DayOfMonth = Convert.ToInt32(ddlScheduleDaysOfMonth.SelectedValue);
            }
            if (rdBtnScheduleYearly.Checked)
            {
                eventschedule.YearlyMonth = Convert.ToInt32(ddlScheduleMonthsOfYear.SelectedValue);
                eventschedule.YearlyDay = Convert.ToInt32(ddlScheduleDaysOfMonthOfYear.SelectedValue);
            }
            else
            {
                eventschedule.YearlyMonth = null;
                eventschedule.YearlyDay = null;
            }

            if (rdBtnScheduleWeekly.Checked || rdBtnScheduleMonthly.Checked || rdBtnScheduleYearly.Checked)
            {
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
                    eventschedule.RecurranceOccurances = txtScheduleRecurOccurrences.Text == ""
                        ? (int?)null
                        : Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                    eventschedule.RecurranceEndDate = Convert.ToDateTime(hdnOccurEnddate.Value);
                }

                try
                {
                    if (DateTime.TryParse(txtScheduleRecurStartTime.Text, out dt))
                        eventschedule.RecurranceStartTime = Convert.ToString(txtScheduleRecurStartTime.Text);
                }
                catch
                {
                    eventschedule.RecurranceStartTime = null;
                }

                if (txtScheduleRecurEndTime.Text == "")
                {
                    eventschedule.RecurranceEndTime = Convert.ToString("11:59 PM");
                }
                else
                {
                    if (DateTime.TryParse(txtScheduleRecurEndTime.Text, out dt))
                        eventschedule.RecurranceEndTime = Convert.ToString(txtScheduleRecurEndTime.Text);
                    else
                        eventschedule.RecurranceEndTime = Convert.ToString("11:59 PM");
                }
                eventschedule.RecurranceNumberOfNights = txtScheduleRecurNights.Text == ""
                    ? (int?)null
                    : Convert.ToInt32(txtScheduleRecurNights.Text);
            }

            eventschedule.AddInterval = chkScheduleIsAddInterval.Checked;
            eventschedule.BlockName = txtScheduleIntervalBlockName.Text == ""
                ? null
                : txtScheduleIntervalBlockName.Text;
            eventschedule.BlockMinutes = txtScheduleIntervalMinutes.Text == ""
                ? (int?)null
                : Convert.ToInt32(txtScheduleIntervalMinutes.Text);
            eventschedule.BlockOccurances = txtScheduleIntervalOccurrences.Text == ""
                ? (int?)null
                : Convert.ToInt32(txtScheduleIntervalOccurrences.Text);
            eventschedule.BlockCount = txtScheduleIntervalBlockCount.Text == ""
                ? (int?)null
                : Convert.ToInt32(txtScheduleIntervalBlockCount.Text);
            eventschedule.BlockOverageType = Convert.ToChar(ddlScheduleIntervalBlockOverage.SelectedValue);
            eventschedule.BlockOverageValue = txtScheduleIntervalBlockOverage.Text == ""
                ? (int?)null
                : Convert.ToInt32(txtScheduleIntervalBlockOverage.Text);
            if (!String.IsNullOrEmpty(ScheduleIntervalOfferId) && Convert.ToInt32(ScheduleIntervalOfferId.ToString()) > 0)
                eventschedule.BlockOfferID = Convert.ToInt32(ScheduleIntervalOfferId.ToString());
            eventschedule.CreatedBy = _objSessionInfo.LoginName;
            eventschedule.BlockCode = DateTime.Now.ToString().GetHashCode().ToString("x").ToUpper();
            result = new EventManagementDal().InsertEventDetails(eventschedule);
            return result;
        }

        #region Recurring functionality

        private List<EventSchedules> GetScheduleRecurranceCount()
        {
            var lstEventSchedules = new List<EventSchedules>();
            if (rdBtnScheduleWeekly.Checked)
            {
                lstEventSchedules = IsWeeklyChecked();
            }
            else if (rdBtnScheduleMonthly.Checked)
            {
                lstEventSchedules = IsMonthlyChecked();
            }
            else if (rdBtnScheduleYearly.Checked)
            {
                lstEventSchedules = IsYearlyChecked();
            }
            return lstEventSchedules;
        }

        private long SaveScheduleRecurrance(List<EventSchedules> lstEventSchedules, long eventId)
        {
            long result = 0;
            foreach (EventSchedules eventSchedules in lstEventSchedules)
            {
                eventSchedules.EventID = eventId;
                eventSchedules.BCode = DateTime.Now.ToString().GetHashCode().ToString("x").ToUpper();
                eventSchedules.CreatedBy = _objSessionInfo.LoginName;
                result = new EventManagementDal().InsertEventScheduleDetails(eventSchedules);
            }
            return result;
        }
        /// <summary>
        /// Is Weekly Checked
        /// </summary>
        /// <returns></returns>
        public List<EventSchedules> IsWeeklyChecked()
        {
            var lstEventSchedules = new List<EventSchedules>();

            DateTime startDate = Convert.ToDateTime(txtScheduleRecurStartDate.Text);
            DateTime endDate = txtScheduleRecurEndDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurEndDate.Text);

            if (rdBtnScheduleRecurOccurrences.Checked)
            {
                var countOccur = 0;
                if (txtScheduleRecurOccurrences.Text != null && txtScheduleRecurOccurrences.Text != string.Empty)
                {
                    countOccur = Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                }
                endDate = startDate.AddDays(countOccur * 7);
            }
            else
            {
                endDate = Convert.ToDateTime(txtScheduleRecurEndDate.Text);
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
                string endTme = "";
                if (String.IsNullOrEmpty(txtScheduleRecurEndTime.Text))
                    endTme = Convert.ToString("11:59 PM");
                else
                    endTme = txtScheduleRecurEndTime.Text;
                DateTime availableScheduleEndDateTime = DateTime.Parse(testDate.Date.ToShortDateString() + ' ' + endTme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                var countOccured = 0;
                if (txtScheduleRecurOccurrences.Text != null && txtScheduleRecurOccurrences.Text != string.Empty)
                {
                    countOccured = Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                }
                switch (testDate.DayOfWeek)
                {

                    case DayOfWeek.Monday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Monday") != null)
                        {
                            if (rdBtnScheduleRecurOccurrences.Checked)
                            {
                                if (lstEventSchedules.Count >= countOccured)
                                    break;
                            }
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Tuesday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Tuesday") != null)
                        {
                            if (rdBtnScheduleRecurOccurrences.Checked)
                            {
                                if (lstEventSchedules.Count >= countOccured)
                                    break;
                            }
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Wednesday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Wednesday") != null)
                        {
                            if (rdBtnScheduleRecurOccurrences.Checked)
                            {
                                if (lstEventSchedules.Count >= countOccured)
                                    break;
                            }
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Thursday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Thursday") != null)
                        {
                            if (rdBtnScheduleRecurOccurrences.Checked)
                            {
                                if (lstEventSchedules.Count >= countOccured)
                                    break;
                            }
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Friday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Friday") != null)
                        {
                            if (rdBtnScheduleRecurOccurrences.Checked)
                            {
                                if (lstEventSchedules.Count >= countOccured)
                                    break;
                            }
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Saturday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Saturday") != null)
                        {
                            if (rdBtnScheduleRecurOccurrences.Checked)
                            {
                                if (lstEventSchedules.Count >= countOccured)
                                    break;
                            }
                            eventSchedules.StartDateTime = availableScheduleStartDateTime;
                            eventSchedules.EndDateTime = availableScheduleEndDateTime;
                            lstEventSchedules.Add(eventSchedules);
                        }
                        break;
                    case DayOfWeek.Sunday:
                        if (chkLstScheduleWekDays.Items.Cast<ListItem>().FirstOrDefault(item => item.Selected && item.Text == "Sunday") != null)
                        {
                            if (rdBtnScheduleRecurOccurrences.Checked)
                            {
                                if (lstEventSchedules.Count >= countOccured)
                                    break;
                            }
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

            DateTime startDate = Convert.ToDateTime(txtScheduleRecurStartDate.Text);
            DateTime endDate = txtScheduleRecurEndDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurEndDate.Text);
            int startday = startDate.Day;
            int dayOfMonth = Convert.ToInt32(ddlScheduleDaysOfMonth.SelectedValue);
            if (rdBtnScheduleRecurOccurrences.Checked)
            {
                var countOccur = Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                if (startday == dayOfMonth)
                {
                    endDate = startDate.AddMonths(countOccur - 1);
                }
                else
                {
                    endDate = startDate.AddMonths(countOccur);
                }
            }
            else
            {
                endDate = Convert.ToDateTime(txtScheduleRecurEndDate.Text);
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

                string endTme = "";
                if (String.IsNullOrEmpty(txtScheduleRecurEndTime.Text))
                    endTme = Convert.ToString("11:59 PM");
                else
                    endTme = txtScheduleRecurEndTime.Text;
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

            DateTime startDate = Convert.ToDateTime(txtScheduleRecurStartDate.Text);
            DateTime endDate = txtScheduleRecurEndDate.Text == "" ? DateTime.MinValue : Convert.ToDateTime(txtScheduleRecurEndDate.Text);

            int dayOfMonth = Convert.ToInt32(ddlScheduleDaysOfMonthOfYear.SelectedValue); ;
            int month = Convert.ToInt32(ddlScheduleMonthsOfYear.SelectedValue);
            int startday = startDate.Day;
            int stratmonth = startDate.Month;
            if (rdBtnScheduleRecurOccurrences.Checked)
            {
                var countOccur = Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                if (dayOfMonth == startday && month == stratmonth)
                {
                    endDate = startDate.AddYears(countOccur - 1);
                }
                else
                {
                    endDate = startDate.AddYears(countOccur);
                }
            }
            else
            {
                endDate = Convert.ToDateTime(txtScheduleRecurEndDate.Text);
            }

            TimeSpan diff = endDate - startDate;
            int days = diff.Days;
            for (var i = 0; i <= days; i++)
            {
                EventSchedules eventSchedules = new EventSchedules();
                var testDate = startDate.AddDays(i);

                string tme = txtScheduleRecurStartTime.Text;
                DateTime availableScheduleStartDateTime = DateTime.Parse(testDate.Date.ToShortDateString() + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);

                string endTme = "";
                if (String.IsNullOrEmpty(txtScheduleRecurEndTime.Text))
                    endTme = Convert.ToString("11:59 PM");
                else
                    endTme = txtScheduleRecurEndTime.Text;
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
            if (lbScheduleProperty.SelectedValue == "0")
            {
                lblMessage.Text = "Property Is Required";
                return false;
            }
            if (!(rdbtnSpecificDate.Checked || rdBtnScheduleWeekly.Checked || rdBtnScheduleMonthly.Checked || rdBtnScheduleYearly.Checked))
            {
                lblMessage.Text = "Event Schedule Builder Is Required";
                return false;
            }
            if (rdbtnSpecificDate.Checked)
            {
                if (FormValidator.IsValidDateTime(txtScheduleStartDate.Text, lblMessage, "Specific schedule start date")) return false;
                if (FormValidator.IsRequired(txtStartScheduletime, lblMessage, "Specific schedule start time")) return false;
                if (FormValidator.IsValidDateTime(txtScheduleEndDate.Text, lblMessage, "Specific schedule end date")) return false;
                if (FormValidator.ValidateDates(Convert.ToDateTime(txtScheduleStartDate.Text), Convert.ToDateTime(txtScheduleEndDate.Text), lblMessage, "Specific schedule Start date should be less than End date")) return false;
                if (FormValidator.ValidateDates(Convert.ToDateTime(hdnMasterStartdate.Value), Convert.ToDateTime(txtScheduleStartDate.Text), lblMessage, "Specific schedule Start date should be greater than Master Event Start date")) return false;
                if (FormValidator.ValidateDates(Convert.ToDateTime(txtScheduleEndDate.Text), Convert.ToDateTime(hdnMasterEnddate.Value), lblMessage, "Specific schedule End date should be less than Master Event End date")) return false;
            }
            if (rdBtnScheduleWeekly.Checked)
            {
                bool isWeekDaySelected = chkLstScheduleWekDays.Items.Cast<ListItem>().Any(lst => lst.Selected);
                if (isWeekDaySelected == false)
                {
                    lblMessage.Text = "Weekly schedule requires atleast one weekday selected";
                    return false;
                }
            }
            if (rdBtnScheduleWeekly.Checked || rdBtnScheduleMonthly.Checked || rdBtnScheduleYearly.Checked)
            {
                if (FormValidator.IsValidDateTime(txtScheduleRecurStartDate.Text, lblMessage, "Recurring schedule start date")) return false;
                if (FormValidator.ValidateDates(Convert.ToDateTime(hdnMasterStartdate.Value), Convert.ToDateTime(txtScheduleRecurStartDate.Text), lblMessage, "Recurring schedule Start date should be greater than Master Event Start date")) return false;
                if (rdBtnScheduleRecurEndBy.Checked)
                {
                    if (FormValidator.IsValidDateTime(txtScheduleRecurEndDate.Text, lblMessage, "Recurring schedule end date")) return false;
                    if (FormValidator.ValidateDates(Convert.ToDateTime(txtScheduleRecurEndDate.Text), Convert.ToDateTime(hdnMasterEnddate.Value), lblMessage, "Recurring schedule End date should be less than Master Event End date")) return false;
                }
                if (rdBtnScheduleRecurOccurrences.Checked)
                {
                    if (FormValidator.IsRequired(txtScheduleRecurOccurrences, lblMessage, "Recurring Occurrences")) return false;
                    if (FormValidator.IsNonNegative(txtScheduleRecurOccurrences.Text, lblMessage, "Recurring Occurrences")) return false;
                }

                if (FormValidator.IsRequired(txtScheduleRecurStartTime, lblMessage, "Recurring schedule start time")) return false;
                //if (FormValidator.IsRequired(txtScheduleRecurEndTime, lblMessage, "Recurring schedule end time")) return false;            
            }
            if (chkScheduleIsAddInterval.Checked)
            {
                if (FormValidator.IsRequired(txtScheduleIntervalBlockName, lblMessage, "Block Name")) return false;
                if (FormValidator.IsRequired(txtScheduleIntervalBlockCount, lblMessage, "Block Count")) return false;
                //if (FormValidator.IsRequired(txtScheduleIntervalBlockOverage, lblMessage, "Block Overage")) return false;
                if (String.IsNullOrEmpty(txtScheduleIntervalMinutes.Text) && String.IsNullOrEmpty(txtScheduleIntervalOccurrences.Text))
                {
                    lblMessage.Text = "Block Minutes or Occurrences is required.";
                    return false;
                }
                if (!String.IsNullOrEmpty(txtScheduleIntervalMinutes.Text) && Convert.ToInt64(txtScheduleIntervalMinutes.Text) == 0)
                {
                    lblMessage.Text = "Block Minutes should be greater than zero.";
                    return false;
                }
                if (!String.IsNullOrEmpty(txtScheduleIntervalOccurrences.Text) && Convert.ToInt64(txtScheduleIntervalOccurrences.Text) == 0)
                {
                    lblMessage.Text = "Occurrences should be greater than zero.";
                    return false;
                }
                if (!String.IsNullOrEmpty(txtScheduleIntervalMinutes.Text) && !String.IsNullOrEmpty(txtScheduleIntervalOccurrences.Text))
                {
                    if (rdbtnSpecificDate.Checked)
                    {

                        string dte = txtScheduleStartDate.Text;
                        string tme = txtStartScheduletime.Text;
                        DateTime availableScheduleStartDateTime = DateTime.Parse(dte + ' ' + tme,
                            CultureInfo.InvariantCulture, DateTimeStyles.None);

                        string dte1 = txtScheduleEndDate.Text;
                        string tme1 = "";
                        if (String.IsNullOrEmpty(txtScheduleEndTime.Text))
                            tme1 = Convert.ToString("11:59 PM");
                        else
                            tme1 = txtScheduleEndTime.Text;
                        DateTime availableScheduleEndDateTime = DateTime.Parse(dte1 + ' ' + tme1,
                            CultureInfo.InvariantCulture, DateTimeStyles.None);
                        int TotalMin = Convert.ToInt32((availableScheduleEndDateTime - availableScheduleStartDateTime).TotalMinutes);
                        if (TotalMin < (Convert.ToInt32(txtScheduleIntervalMinutes.Text) * Convert.ToInt32(txtScheduleIntervalOccurrences.Text)))
                        {
                            lblMessage.Text = "Block Minutes cannot exceed schedule limit.";
                            return false;
                        }

                    }
                    else if (rdBtnScheduleWeekly.Checked || rdBtnScheduleMonthly.Checked || rdBtnScheduleYearly.Checked)
                    {
                        string dte = txtScheduleRecurStartDate.Text;
                        string tme = txtScheduleRecurStartTime.Text;
                        DateTime availableScheduleStartDateTime = DateTime.Parse(dte + ' ' + tme,
                            CultureInfo.InvariantCulture, DateTimeStyles.None);

                        string dte1 = txtScheduleRecurStartDate.Text;
                        string tme1 = "";
                        if (String.IsNullOrEmpty(txtScheduleRecurEndTime.Text))
                            tme1 = Convert.ToString("11:59 PM");
                        else
                            tme1 = txtScheduleRecurEndTime.Text;
                        DateTime availableScheduleEndDateTime = DateTime.Parse(dte1 + ' ' + tme1,
                            CultureInfo.InvariantCulture, DateTimeStyles.None);
                        int TotalMin = Convert.ToInt32((availableScheduleEndDateTime - availableScheduleStartDateTime).TotalMinutes);
                        if (TotalMin < (Convert.ToInt32(txtScheduleIntervalMinutes.Text) * Convert.ToInt32(txtScheduleIntervalOccurrences.Text)))
                        {
                            lblMessage.Text = "Block Minutes cannot exceed schedule limit.";
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        #endregion

        private void BindEventTypeList()
        {
            ddlScheduleEventType.DataSource = _manageEventDal.GetAllEventTypeList(new EventTypeDetail { Active = true }); ;
            ddlScheduleEventType.DataTextField = "EventTypeName";
            ddlScheduleEventType.DataValueField = "EventTypeID";
            ddlScheduleEventType.DataBind();
            ddlScheduleEventType.Items.Insert(0, "Select");
        }

        private void LoadPropertyData()
        {
            try
            {
                var propertyIds = Session["AssignedProperties"];
                var dsProperties = _manageEventDal.GetEventGroupProperty(propertyIds.ToString());
                if (dsProperties != null && dsProperties.Tables != null && dsProperties.Tables.Count > 0)
                {
                    DataRow selectRow = dsProperties.Tables[0].NewRow();
                    selectRow["Name"] = "Select";
                    selectRow["PropertyID"] = "0";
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
                    var dsMasterEventDetails = _manageEventDal.GetMasterEventDetailsByMasterEventId(MasterEventId, 0);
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
                        hdnMasterStartdate.Value = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["StartDate"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["StartDate"]
                                : string.Empty);
                        hdnMasterEnddate.Value = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["EndDate"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["EndDate"]
                                : string.Empty);
                        string offerLevelId = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferLevelID"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["OfferLevelID"]
                                : string.Empty);
                        if (offerLevelId != "2")
                        {
                            btnScheduleAddOffer.Enabled = false;
                            txtOffer.Text = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferName"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["OfferName"]
                                : string.Empty);
                            ScheduleAddOfferId = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferId"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["OfferId"]
                                : string.Empty);
                            txtScheduleIntervalOffer.Text = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferName"] != DBNull.Value
                                                            ? dsMasterEventDetails.Tables[0].Rows[0]["OfferName"]
                                                            : string.Empty);
                            ScheduleIntervalOfferId = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferId"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["OfferId"]
                                : string.Empty);
                        }
                        if (offerLevelId != "3")
                        {
                            btnScheduleIntervalOffer.Enabled = false;
                            txtScheduleIntervalOffer.Text = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferName"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["OfferName"]
                                : string.Empty);
                            ScheduleIntervalOfferId = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferId"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["OfferId"]
                                : string.Empty);
                        }
                        if(offerLevelId == "2")
                        {
                            bool isMasterEventActive = _manageEventDal.GetMasterEventActiveStatus(MasterEventId);
                            if(isMasterEventActive)
                            {
                                btnScheduleAddOffer.Enabled = false;
                            }
                            else
                            {
                                btnScheduleAddOffer.Enabled = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "EVTEventScheduleAdd", ex.Message);
            }
        }

        public void CloseOfferSearchPopUp()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divOfferSearchPopup');", true);
        }

        public void IsRadioChecked()
        {
            if (rdBtnScheduleRecurEndBy.Checked)
            {
                txtScheduleRecurOccurrences.Enabled = false;
            }
        }
        #endregion


        protected void chkScheduleIsAddInterval_CheckedChanged(object sender, EventArgs e)
        {
            if (chkScheduleIsAddInterval.Checked)
            {
                pnlIntervalCheck.Enabled = true;
                txtScheduleIntervalMinutes.Enabled = true;
                txtScheduleIntervalBlockName.Enabled = true;
                txtScheduleIntervalBlockCount.Enabled = true;
                txtScheduleIntervalBlockOverage.Enabled = true;
                ddlScheduleIntervalBlockOverage.Enabled = true;
                txtScheduleIntervalOccurrences.Enabled = true;
            }
            else
            {
                pnlIntervalCheck.Enabled = false;
                txtScheduleIntervalMinutes.Enabled = false;
                txtScheduleIntervalBlockName.Enabled = false;
                txtScheduleIntervalBlockCount.Enabled = false;
                txtScheduleIntervalBlockOverage.Enabled = false;
                ddlScheduleIntervalBlockOverage.Enabled = false;
                txtScheduleIntervalOccurrences.Enabled = false;
            }
        }

        protected void ddlScheduleEventType_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlScheduleEventType.SelectedItem.Text != "Select")
            {
                EventTypeDetail objEventType = new EventTypeDetail();
                objEventType = new EventManagementDal().GetEventTypeByEventTypeID(Convert.ToInt64(ddlScheduleEventType.SelectedValue));

                if (objEventType != null)
                {
                    if (objEventType.IsInterval)
                    {
                        pnlAddIntervalCheck.Visible = true;
                    }
                    else
                    {
                        pnlAddIntervalCheck.Visible = false;
                    }
                }
                else
                {
                    pnlAddIntervalCheck.Visible = false;
                }
            }
            else
            {
                pnlAddIntervalCheck.Visible = false;
            }
            chkScheduleIsAddInterval_CheckedChanged(null, null);
        }
    }
}
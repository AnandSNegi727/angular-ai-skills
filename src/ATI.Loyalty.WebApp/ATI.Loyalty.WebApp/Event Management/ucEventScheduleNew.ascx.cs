using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using Entity;
using Infragistics.Web.UI.EditorControls;
using System.Web.UI.HtmlControls;
using System.Drawing;
using BUSINESS.DAL;


namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class ucEventScheduleNew : System.Web.UI.UserControl
    {
        private SessionInfo _objSessionInfo = new SessionInfo();
        private  List<EventTypeDetail> cachedEventTypeList = null;
        EventManagementDal manageEventDAL = new EventManagementDal();       
         
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }

                var objEntity = new EventTypeDetail();
                objEntity.Active = true;
                cachedEventTypeList = manageEventDAL.GetAllEventTypeList(objEntity);
                BindEventTypeList(cachedEventTypeList);
                LoadPropertyData();
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ucEventScheduleNew", ex.Message);
            }
        }

        protected void btnSaveSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                EventManagementDal eventDAL = new EventManagementDal();
                Event eventschedule = new Event();
                eventschedule.EventID = 1;
                eventschedule.EventMasterID=1;
                eventschedule.EventName = txtScheduleEventName.Text;
                eventschedule.EventDesc = txtScheduleDescription.Text;
                eventschedule.EventCode = txtScheduleMasterEventCode.Text;
                eventschedule.EventTypeID= Convert.ToInt64(ddlScheduleEventType.SelectedValue);
                eventschedule.Active= Convert.ToBoolean(chkIsEventActive.Checked);

                var chklist = string.Join(", ", lbScheduleProperty.Items.Cast<Infragistics.Web.UI.ListControls.DropDownItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());

                var chklistArray = chklist.Split(',');
                //foreach (string t in chklistArray)
                //{
                //    eventschedule.PropertyID += string.Concat(Convert.ToString((t)), ",");
                //}

                eventschedule.PropertyID=Convert.ToInt64(1); // TODO : Under query
                eventschedule.HostName=txtScheduleHost.Text;
                eventschedule.OfferID=Convert.ToInt64(txtOffer.Text);

                if (rdbtnSpecificDate.Checked)
                {
                    eventschedule.IsSpecificDate = rdbtnSpecificDate.Checked;
                    eventschedule.StartDateTime = Convert.ToDateTime(txtScheduleStartDate.Text);
                    eventschedule.EndDateTime = Convert.ToDateTime(txtScheduleEndDate.Text);
                }
                else if (rdBtnScheduleWeekly.Checked)
                {
                    eventschedule.IsWeekly = rdBtnScheduleWeekly.Checked;
                    if (chkLstScheduleWekDays.SelectedValue == "1")
                        eventschedule.Monday = true;
                    if (chkLstScheduleWekDays.SelectedValue == "2")
                        eventschedule.Tuesday = true;
                    if (chkLstScheduleWekDays.SelectedValue == "3")
                        eventschedule.Wednesday = true;
                    if (chkLstScheduleWekDays.SelectedValue == "4")
                        eventschedule.Thursday = true;
                    if (chkLstScheduleWekDays.SelectedValue == "5")
                        eventschedule.Friday = true;
                    if (chkLstScheduleWekDays.SelectedValue == "6")
                        eventschedule.Saturday = true;
                    if (chkLstScheduleWekDays.SelectedValue == "7")
                        eventschedule.Sunday = true;
                }
                else if (rdBtnScheduleMonthly.Checked)
                {
                    eventschedule.IsMonthly = rdBtnScheduleMonthly.Checked;
                    eventschedule.DayOfMonth = Convert.ToInt32(ddlScheduleDaysOfMonth.SelectedValue);
                }
                else if(rdBtnScheduleYearly.Checked)
                {
                    eventschedule.IsYearly = rdBtnScheduleYearly.Checked;
                    eventschedule.YearlyMonth = Convert.ToInt32(ddlScheduleMonthsOfYear.SelectedValue);
                    eventschedule.YearlyDay = Convert.ToInt32(ddlScheduleDaysOfMonthOfYear.SelectedValue);
                }

                if (rdBtnScheduleWeekly.Checked || rdBtnScheduleMonthly.Checked || rdBtnScheduleYearly.Checked)
                {
                    eventschedule.RecurranceStartDate = Convert.ToDateTime(txtScheduleRecurStartDate.Text);
                    eventschedule.RecurranceEndDate = Convert.ToDateTime(txtScheduleRecurEndDate.Text);
                    eventschedule.RecurranceOccurances = Convert.ToInt32(txtScheduleRecurOccurrences.Text);
                    eventschedule.RecurranceStartTime = Convert.ToString(txtScheduleRecurStartTime.Text);
                    eventschedule.RecurranceEndTime = Convert.ToString(txtScheduleRecurEndTime.Text);
                    eventschedule.RecurranceNumberOfNights = Convert.ToInt32(txtScheduleRecurNights.Text);
                }
                
                eventschedule.AddInterval = chkScheduleIsAddInterval.Checked;
                eventschedule.BlockName = txtScheduleIntervalBlockName.Text;
                eventschedule.BlockMinutes = Convert.ToInt32(txtScheduleIntervalMinutes.Text);
                eventschedule.BlockOccurances = Convert.ToInt32(txtScheduleIntervalOccurrences.Text);
                eventschedule.BlockCount = Convert.ToInt32(txtScheduleIntervalBlockCount.Text);
                eventschedule.BlockOverageType = Convert.ToChar(ddlScheduleIntervalBlockOverage.SelectedValue);
                eventschedule.BlockOverageValue=Convert.ToInt32(txtScheduleIntervalBlockOverage.Text);
                eventschedule.BlockOfferID = Convert.ToInt32(txtScheduleIntervalOffer.Text);
                eventschedule.CreatedBy = _objSessionInfo.LoginName;

                long result = new EventManagementDal().InsertEventDetails(eventschedule);
                if (result > 0)
                {
                    Response.Redirect("MasterEvent.aspx", false);
                }                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSaveSchedule_Click", "ucEventScheduleNew", ex.Message);
            }
        }
       
        protected void btnCancelSchedule_Click(object sender, EventArgs e)
        {                      	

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
                    lbScheduleProperty.TextField = "Name";
                    lbScheduleProperty.ValueField = "PropertyID";
                    lbScheduleProperty.DataBind();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadPropertyData", "ucEventScheduleNew", ex.Message);
            }
        }
    }
}
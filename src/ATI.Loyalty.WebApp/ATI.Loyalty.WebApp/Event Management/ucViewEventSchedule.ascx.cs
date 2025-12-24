using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.DAL;
using Entity;
using Infragistics.Web.UI.GridControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.UserControls;

namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class ucViewEventSchedule : BaseUserControl
    {

        EventManagementDal awardDAL = new EventManagementDal();
        EventScheduleOneTime eventSchedule = new EventScheduleOneTime();
        SessionInfo _objGetSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        public TextBox OfferTextbox { get { return txtOffer; } }

        public long OfferSearchId
        {
            get { return (long)ViewState["OfferSearchID"]; }
            set { ViewState["OfferSearchID"] = value; }
        }

        public long EventMasterID
        {
            get { return (long)ViewState["EventMasterID"]; }
            set { ViewState["EventMasterID"] = value; }
        }
        public long EventID
        {
            get { return (long)ViewState["EventID"]; }
            set { ViewState["EventID"] = value; }
        }
        public long PickedUpCount
        {
            get { return (long)ViewState["PickedUpCount"]; }
            set { ViewState["PickedUpCount"] = value; }
        }
        public long EventScheduleBlockID
        {
            get { return (long)ViewState["EventScheduleBlockID"]; }
            set { ViewState["EventScheduleBlockID"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objGetSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] != null)
                {
                    _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                }
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                bool visibility = true;
                if (_objGroupPermission != null)
                {
                    if (!_objGroupPermission.EBM_DELETEBLOCK)
                        visibility = false;
                    else visibility = true;
                }
                PopulateGridData(Convert.ToInt64(Request.QueryString["EventScheduleId"]), visibility);
                if (!_objGroupPermission.EBM_EVENTSCHEDULEEDIT)
                {
                    btnSave.Enabled = false;
                    btnSave.RemoveCssClass("CommandButton");
                    btnSave.AddCssClass("InactiveCommandButton");
                }
                else
                {
                    btnSave.Enabled = true;
                    btnSave.RemoveCssClass("InactiveCommandButton");
                    btnSave.AddCssClass("CommandButton");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ucViewEventSchedule", ex.Message);
            }

        }
        #region Bind Data

        public void PopulateEventTypeDropdown()
        {
            EventScheduleSummaryDAL dal = new EventScheduleSummaryDAL();
            List<ATI.Loyalty.WebApp.Entity.EventType> eventTypeList = dal.GetEventTypes();
            ATI.Loyalty.WebApp.Entity.EventType selectEventType = new ATI.Loyalty.WebApp.Entity.EventType { EventTypeName = "Select", EventTypeID = -1 };
            eventTypeList.Insert(0, selectEventType);
            ddlEventType.DataSource = eventTypeList;
            ddlEventType.DataTextField = "EventTypeName";
            ddlEventType.DataValueField = "EventTypeID";
            ddlEventType.DataBind();
        }

        public void PopulateEventScheduleData(long? EventScheduleId)
        {
            LoggingManager.WriteInfo("PopulateEventScheduleData() Method Start");
            PopulateEventTypeDropdown();
            PopulatePropertyDropdown();
            List<EventScheduleOneTime> lstEventSchedule = new List<EventScheduleOneTime>();
            lstEventSchedule = awardDAL.GetOneTimeEventSchedule(EventScheduleId);
            if (lstEventSchedule.Count > 0)
            {
                txtMasterEventCode.Text = lstEventSchedule[0].MasterEventCode.ToString();
                txtMasterEventName.Text = lstEventSchedule[0].MasterEventName;
                txtEventName.Text = lstEventSchedule[0].EventName;
                txtHost.Text = lstEventSchedule[0].HostName.ToString();
                txtOffer.Text = lstEventSchedule[0].OfferName;
                hdnOffer.Value = lstEventSchedule[0].OfferID.ToString();
                txtDescription.Text = lstEventSchedule[0].Description;
                DateTime onlyStartDate = lstEventSchedule[0].StartDateTime;
                txtStartDate.Text = onlyStartDate.Date.ToShortDateString();
                DateTime onlyEndDate = lstEventSchedule[0].EndDateTime;
                txtEndDate.Text = onlyEndDate.Date.ToShortDateString();
                EventMasterID = lstEventSchedule[0].MasterEventID;
                txtStarttime.Text = lstEventSchedule[0].StartTime.ToString();
                txtEndTime.Text = lstEventSchedule[0].EndTime.ToString();
                DateTime StartDate = lstEventSchedule[0].StartDateTime;
                DateTime EndDate = lstEventSchedule[0].EndDateTime;
                TimeSpan ts = EndDate - StartDate;
                int days = Math.Abs(ts.Days);
                txtNoOfNight.Text = Convert.ToString(days);
                chkActive.Checked = lstEventSchedule[0].Active;
                txtTotalBlockCount.Text = lstEventSchedule[0].BlockCount.ToString();
                txtAvailable.Text = lstEventSchedule[0].Available.ToString();
                txtRSVP.Text = lstEventSchedule[0].RSVP.ToString();
                txtPickedUp.Text = lstEventSchedule[0].PickedUp.ToString();
                txtNoShow.Text = lstEventSchedule[0].NoShow.ToString();
                txtCancelled.Text = lstEventSchedule[0].Cancelled.ToString();
                txtWaitListed.Text = lstEventSchedule[0].WaitList.ToString();
                ddlEventType.SelectedValue = lstEventSchedule[0].EventTypeID.ToString();
                ddlProperty.SelectedValue = lstEventSchedule[0].PropertyID.ToString();
                hdnScheduleId.Value = EventScheduleId.ToString();
                EventID = lstEventSchedule[0].EventId;
                long OfferLevelID = lstEventSchedule[0].OfferLevelID;
                //button add or change should only be active is offer level is shcedule and scheduleS is inactive
                bool isMasterEventActive = awardDAL.GetMasterEventActiveStatus(lstEventSchedule[0].MasterEventID);
                if (OfferLevelID != 2 || isMasterEventActive)
                {
                    btnAddChange.Enabled = false;
                }
                else if (OfferLevelID == 2 && !isMasterEventActive)
                    btnAddChange.Enabled = true;
            }
            LoggingManager.WriteInfo("PopulateEventScheduleData() Method End");

        }

        public void PopulatePropertyDropdown()
        {
            try
            {
                var propertyIds = Session["AssignedProperties"];
                var dsProperties = awardDAL.GetEventGroupProperty(propertyIds.ToString());
                if (dsProperties != null && dsProperties.Tables != null && dsProperties.Tables.Count > 0)
                {
                    DataRow selectRow = dsProperties.Tables[0].NewRow();
                    selectRow["Name"] = "Select";
                    selectRow["PropertyID"] = "-1";
                    dsProperties.Tables[0].Rows.InsertAt(selectRow, 0);
                    ddlProperty.DataSource = dsProperties.Tables[0];
                    ddlProperty.DataTextField = "Name";
                    ddlProperty.DataValueField = "PropertyID";
                    ddlProperty.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PopulatePropertyDropdown", "ucViewEventSchedule", ex.Message);

            }
        }

        public void PopulateGridData(long? EventScheduleId, bool visibility)
        {
            try
            {
                List<EventScheduleOneTime> lstEventSchedule = new List<EventScheduleOneTime>();

                lstEventSchedule = awardDAL.GetoneTimeScheduleBlock(EventScheduleId, visibility);
                whdgViewEventScheduleGrid.ClearTemplates();
                whdgViewEventScheduleGrid.DataSource = lstEventSchedule;
                whdgViewEventScheduleGrid.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PopulateGridData", "ucViewEventSchedule", ex.Message);

            }
        }
        #endregion

        protected void btnAddChange_Click(object sender, EventArgs e)
        {
            string currentPageFileName = new FileInfo(this.Request.Url.LocalPath).Name;
            if (currentPageFileName == "EVTEventScheduleSummary.aspx")
            {
                var eventSchedule = (EVTEventScheduleSummary)this.Page;
                eventSchedule.CloseViewEventSchedulePopup();
                eventSchedule.OpenOfferSearchPopup("ViewEventSchedule");
            }
            else if (currentPageFileName == "EVTManageOnetimeSchedule.aspx")
            {
                var eventSchedule = (EVTManageOnetimeSchedule)this.Page;
                eventSchedule.OpenOfferSearchPopup("OnetimeSchedule");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + EventMasterID, false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCancel_Click", "ucViewEventSchedule", ex.Message);

            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {
                    long returnMasterEventId = 0;
                    eventSchedule.EventScheduleID = Convert.ToInt64(hdnScheduleId.Value);
                    eventSchedule.EventName = txtEventName.Text;
                    eventSchedule.EventTypeID = Convert.ToInt64(ddlEventType.SelectedValue.ToString());
                    eventSchedule.Active = Convert.ToBoolean(chkActive.Checked);
                    eventSchedule.PropertyID = Convert.ToInt64(ddlProperty.SelectedValue.ToString());
                    eventSchedule.HostName = txtHost.Text;
                    eventSchedule.Description = txtDescription.Text;
                    eventSchedule.StartDateTime = Convert.ToDateTime(txtStartDate.Text);
                    eventSchedule.EndDateTime = Convert.ToDateTime(txtEndDate.Text);
                    eventSchedule.StartDateTime = Convert.ToDateTime(txtStartDate.Text + " " + txtStarttime.Text);
                    eventSchedule.EndDateTime = Convert.ToDateTime(txtEndDate.Text + " " + txtEndTime.Text);
                    eventSchedule.UpdatedDate = System.DateTime.Now;
                    eventSchedule.UpdatedBy = _objGetSessionInfo.LoginName;
                    if (ViewState["OfferSearchID"] != null)
                    {
                        eventSchedule.OfferID = OfferSearchId;     //From View State While Add/Change Selected
                    }
                    else
                    {
                        eventSchedule.OfferID = Convert.ToInt64(hdnOffer.Value);
                    }
                    returnMasterEventId = awardDAL.UpdateOneTimeEventSchedule(eventSchedule);
                    PopulateEventScheduleData(Convert.ToInt64(hdnScheduleId.Value));
                    ucViewEventSchedule obj = new ucViewEventSchedule();
                    obj.PopulateGridData(Convert.ToInt64(hdnScheduleId.Value), true);
                    if (returnMasterEventId > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Event Schedule updated Successfully!',1);", true);
                        if (Session["EventScheduleID"] != null)
                        {
                            Session.Remove("EventScheduleID");
                        }
                    }
                    else
                        ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Event Schedule not save. Please try again later!',0);", true);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ucViewEventSchedule", ex.Message);
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnRedirectionEnabled.Value == "1")
                    Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + EventMasterID, false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnClose_Click", "EVTEventScheduleAdd", ex.Message);
            }
        }

        protected void lnkBlockName_Command(object sender, CommandEventArgs e)
        {
            Response.Redirect("EVTViewBlock.aspx?EventScheduleBlockID=" + e.CommandArgument.ToString() + "&MasterEventId=" + EventMasterID, false);
        }

        protected void imgbtnDelete_Command(object sender, CommandEventArgs e)
        {


            if (PickedUpCount > 0)
            {
                //do not allow to delete
                string message = Globalize("PickedUpAlert");   //"The Event Block cannot be deleted because some tickets have already been pickedUp.";
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, GlobalResourceKeys.ALERT_KEY, message);

                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
            }
            else
            {
                new EventManagementDal().UpdateEventScheduleBlock(new EventSheduleBlock { EventScheduleBlockID = Convert.ToInt64(e.CommandArgument), Active = false });

            }


            long ScheduleID = Convert.ToInt64(hdnScheduleId.Value);
            bool visibility = true;
            if (_objGroupPermission != null)
            {
                if (!_objGroupPermission.EBM_DELETEBLOCK)
                    visibility = false;
                else visibility = true;
            }

            PopulateGridData(ScheduleID, visibility);
        }

        protected void btnAddEvent_Click(object sender, EventArgs e)
        {
            string currentPageFileName = new FileInfo(this.Request.Url.LocalPath).Name;
            if (currentPageFileName == "EVTEventScheduleSummary.aspx")
            {
                var eventSchedule = (EVTEventScheduleSummary)this.Page;
                eventSchedule.CloseViewEventSchedulePopup();
                eventSchedule.OpenBlockPopup();
            }
            else if (currentPageFileName == "EVTManageOnetimeSchedule.aspx")
            {
                var eventSchedule = (EVTManageOnetimeSchedule)this.Page;
                eventSchedule.OpenBlockPopUp();
            }

        }

        private bool validate()
        {
            if (FormValidator.IsRequired(txtEventName, lblErrorMessage, "Event Name")) return false;
            if (FormValidator.IsRequired(txtStartDate, lblErrorMessage, "Start Date")) return false;
            if (FormValidator.IsRequired(txtEndDate, lblErrorMessage, "End Date")) return false;
            if (FormValidator.IsRequired(txtStarttime, lblErrorMessage, "Start Time")) return false;
            if (FormValidator.IsDropdownSelected(ddlEventType, lblErrorMessage, "Event Type")) return false;
            if (FormValidator.IsDropdownSelected(ddlProperty, lblErrorMessage, "Property Type")) return false;
            return true;
        }

        protected void whdgViewEventScheduleGrid_CellSelectionChanged(object sender, Infragistics.Web.UI.GridControls.SelectedCellEventArgs e)
        {

            try
            {
                if (e.CurrentSelectedCells.Count > 0 && e.CurrentSelectedCells[0] != null)
                {
                    HiddenField hdnPickedUpCount = e.CurrentSelectedCells[0].Row.Items[9].FindControl("hdnPickedUpCount") as HiddenField;
                    PickedUpCount = Convert.ToInt64(hdnPickedUpCount.Value);

                    if (e.CurrentSelectedCells[0].Column.Key != "EditChild")
                    {
                        if (e.CurrentSelectedCells[0].Column.Key == "BlockName")
                        {
                            HiddenField hdnEventScheduleID = e.CurrentSelectedCells[0].Row.Items[9].FindControl("hdnEventScheduleID") as HiddenField;
                            Session["PropertyIdBasedOnEvent"] = ddlProperty.SelectedValue;
                            if ((hdnEventScheduleID.Value != null) && (hdnEventScheduleID.Value != "0"))
                            {
                                Response.Redirect("EVTViewBlock.aspx?EventScheduleBlockID=" + hdnEventScheduleID.Value + "&MasterEventId=" + EventMasterID, false);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whdgViewEventScheduleGrid_CellSelectionChanged", "Event", ex.Message);
            }
        }

        protected void imgbtnDelete_Click(object sender, ImageClickEventArgs e)
        {
            var btn = (ImageButton)sender;
            string header = Globalize("CONFIRMATION");
            EventScheduleBlockID = Convert.ToInt64(btn.CommandArgument);
            lblConfirmMessage1.Text = Globalize("CONFIRM_DELETE");
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowConfirmPopup", "ShowConfirmPopup('" + header.ToUpper() + "');", true);
            upAlertPopup.Update();
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {

            ScriptManager.RegisterStartupScript(this.Page, GetType(), "CloseConfirmPopup", "CloseConfirmPopup();", true);

            if (PickedUpCount > 0) // todo also i need here if the start date is 
            {
                //do not allow to delete          
                string message = Globalize("PickedUpAlert");   
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, GlobalResourceKeys.ALERT_KEY, message);

                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
            }
            else
            {
                new EventManagementDal().UpdateEventScheduleBlock(new EventSheduleBlock { EventScheduleBlockID = Convert.ToInt64(EventScheduleBlockID), Active = false }); //todo

                long ScheduleID = Convert.ToInt64(hdnScheduleId.Value);
                bool visibility = true;
                if (_objGroupPermission != null)
                {
                    if (!_objGroupPermission.EBM_DELETEBLOCK)
                        visibility = false;
                    else visibility = true;
                }

                PopulateGridData(ScheduleID, visibility);

            }
        }
    }
}
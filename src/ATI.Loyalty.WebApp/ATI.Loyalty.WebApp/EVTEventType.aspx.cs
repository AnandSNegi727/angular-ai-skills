using System;
using System.Collections.Generic;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.Event_Management
{

    public partial class EVTEventType : BasePage
    {
        #region Constants
        private const string INSERT_METHOD_SCRIPT = "Event Type inserted successfully!";
        private const string UPDATE_METHOD_SCRIPT = "Event Type updated successfully!";
        private const string INSERT_ERROR_METHOD_SCRIPT = "Error while inserting Event Type. Event Type already exists.";
        private const string UPDATE_ERROR_METHOD_SCRIPT = "Error while updating Event Type. Event Type already exists.";
        #endregion

        #region privatevariables

        GroupPermissionInfo groupPermission;
        EventTypeDetail _typeDetails = new EventTypeDetail();
        EventManagementDal manageEventDAL = new EventManagementDal();
        static List<EventTypeDetail> cachedEventTypeList = null;
        EventManagementDal awardDal = new EventManagementDal();
        EventManagementDal eventManagementDal = new EventManagementDal();
        private SessionInfo _objSessionInfo;
        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {

            if (this.ValidatePageOnInitialization("EBM_EVENTTYPETABVIEW", "EVENT TYPE VIEW", ref _objSessionInfo, ref groupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        if (Session["UserSessionData"] != null)
                            _objSessionInfo = (SessionInfo)Session["UserSessionData"];

                        btnSave.Enabled = groupPermission.EBM_EVENTTYPETABEDIT;

                    }
                    if (groupPermission != null)
                    {
                        ucManageEventTabs.MasterEventButton.Visible = groupPermission.EBM_MASTEREVENTTABVIEW;
                        ucManageEventTabs.ScheduleButton.Visible = groupPermission.EBM_SCHEDULETABVIEW;
                        ucManageEventTabs.EventTypeButton.Visible = groupPermission.EBM_EVENTTYPETABVIEW;
                        ClearControls();
                        ApplyListBoxFilter();
                    }

                }

            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #region Filter Criteria

        private void ApplyListBoxFilter()
        {
            var objEntity = new EventTypeDetail
            {
                EventTypeName = !string.IsNullOrEmpty(txtEventFilter.Text) ? txtEventFilter.Text : null
            };

            if (ddlStatus.SelectedItem.Text == ActiveFilter.Active.ToString())
            {
                objEntity.Active = true;
            }
            else if (ddlStatus.SelectedItem.Text == ActiveFilter.Inactive.ToString())
            {
                objEntity.Active = false;
            }
            else if (ddlStatus.SelectedItem.Text == ActiveFilter.All.ToString())
            {
                objEntity.Active = null;
            }
            cachedEventTypeList = manageEventDAL.GetAllEventTypeList(objEntity);
            BindEventList(cachedEventTypeList);
            ClearControls();
            EnableDisableControls(false);
        }

        #endregion

        private void BindEventList(List<EventTypeDetail> eventTypeList)
        {
            lstType.DataSource = eventTypeList;
            lstType.DataTextField = "EventTypeName";
            lstType.DataValueField = "EventTypeID";
            lstType.DataBind();
        }

        /// <summary>
        /// Handles the Click event of the btnSaveEvent control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSaveEvent_Click(object sender, EventArgs e)
        {
            BindEventTypeDetails();
            if (hdnID.Value == "0")
            {
                long eventTypeId = eventManagementDal.InsertEventTypeDetails(_typeDetails);
                if (eventTypeId > 0)
                {
                    lblSucessNotification.Text = INSERT_METHOD_SCRIPT;
                    lblSucessNotification.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblSucessNotification.Text = INSERT_ERROR_METHOD_SCRIPT;
                    lblSucessNotification.ForeColor = System.Drawing.Color.Green;
                }
            }
            else
            {
                _typeDetails.EventTypeID = Convert.ToInt64(hdnID.Value);
                long eventTypeId = eventManagementDal.UpdateEventTypeDetails(_typeDetails);
                if (eventTypeId > 0)
                {
                    lblSucessNotification.Text = UPDATE_METHOD_SCRIPT;
                    lblSucessNotification.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblSucessNotification.Text = UPDATE_ERROR_METHOD_SCRIPT;
                    lblSucessNotification.ForeColor = System.Drawing.Color.Green;
                }

            }
            ClearControls();
            ApplyListBoxFilter();
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnRedirectionEnabled.Value == "1")
                    Response.Redirect("EVTManageEventsEdit.aspx", false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnClose_Click", "EVTEventType", ex.Message);
            }
        }

        private void ClearControls()
        {
            txtName.Text = "";
            txtDesc.Text = "";
            chkActive.Checked = false;
            chkReservationStart.Checked = false;
            chkReservationEnd.Checked = false;
            chkHotelRoomType.Checked = false;
            chkTier.Checked = false;
            chkInterval.Checked = false;
        }

        private void BindEventTypeDetails()
        {
            _typeDetails.EventTypeName = txtName.Text;
            _typeDetails.EventTypeDescription = txtDesc.Text;
            _typeDetails.Active = chkActive.Checked;
            _typeDetails.IsReservationStartDateTime = chkReservationStart.Checked;
            _typeDetails.IsReservationEndDateTime = chkReservationEnd.Checked;
            _typeDetails.IsHotelRoomType = chkHotelRoomType.Checked;
            _typeDetails.IsTier = chkTier.Checked;
            _typeDetails.IsInterval = chkInterval.Checked;
            _typeDetails.CreatedBy = _objSessionInfo.LoginName;
            _typeDetails.UpdatedBy = _objSessionInfo.LoginName;

        }

        protected void lstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableDisableControls(true);
            PopulateEventTypeDetails(awardDal.GetEventTypeByEventTypeID(Convert.ToInt64(lstType.SelectedValue)));
        }

        private void PopulateEventTypeDetails(EventTypeDetail eventDetail)
        {
            hdnID.Value = eventDetail.EventTypeID.ToString();
            txtName.Text = eventDetail.EventTypeName;
            txtDesc.Text = eventDetail.EventTypeDescription;
            chkActive.Checked = eventDetail.Active ?? false;
            chkReservationStart.Checked = eventDetail.IsReservationStartDateTime;
            chkReservationEnd.Checked = eventDetail.IsReservationEndDateTime;
            chkHotelRoomType.Checked = eventDetail.IsHotelRoomType;
            chkTier.Checked = eventDetail.IsTier;
            chkInterval.Checked = eventDetail.IsInterval;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstType.SelectedIndex = -1;
            ClearControls();
            EnableDisableControls(false);
        }

        protected void btnAddType_Click(object sender, EventArgs e)
        {
            hdnID.Value = "0";
            ClearControls();
            EnableDisableControls(true);
            chkActive.Checked = true;
            lstType.SelectedIndex = -1;
        }

        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            txtDesc.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            chkReservationStart.Enabled = isControlEnabled;
            chkReservationEnd.Enabled = isControlEnabled;
            chkHotelRoomType.Enabled = isControlEnabled;
            chkTier.Enabled = isControlEnabled;
            chkInterval.Enabled = isControlEnabled;
            if (groupPermission.EBM_EVENTTYPETABEDIT)
            {
                btnSave.Enabled = isControlEnabled;
            }
            btnCancel.Enabled = isControlEnabled;
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Point;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS;
using BUSINESS.Enums;
using BUSINESS.Utility;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Event_Management;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.WebApp.Utitlity;
using Infragistics.Web.UI.Framework.Data;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.WebApp.Resources;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Business.PlayerArchiveModels;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using Microsoft.Extensions.Logging;

namespace ATI.Loyalty.WebApp
{
    public partial class ViewPatronDetails : BasePage
    {
        #region " Private Variables"

        OverrideDAL dal = new OverrideDAL();
        EventBlockManager _eventBlockManager = new EventBlockManager();
        UC_X_OverrideType one;
        IExclusionManager _exclusionManager;
        PlayerManager objPM = new PlayerManager();
        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        EventBlockManager objEventBlock = new EventBlockManager();
        SessionInfo objSessionInfo = new SessionInfo();
        GroupPermissionInfo _objGroupPermission;
        List<EventBlocks> _lstBlockDetails;
        DashBoardOfferManager _objOffer = new DashBoardOfferManager();
        PropertyGroupManager propGroupManager = null;
        private List<EventSheduleBlock> PatronDetailsGridData
        {
            get
            {
                if (ViewState["PatronDetailsGridData"] == null)
                    ViewState["PatronDetailsGridData"] = new List<EventSheduleBlock>();

                return (List<EventSheduleBlock>)ViewState["PatronDetailsGridData"];
            }
            set
            {
                ViewState["PatronDetailsGridData"] = value;
            }
        }

        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }
        private Dictionary<Guid, string> tempList = new Dictionary<Guid, string>();
        private Dictionary<Guid, long> tempIds = new Dictionary<Guid, long>();
        long playerId = 0;

        private const string BLOCK_ALLOCATION_ID = "BlocationId";
        #endregion

        #region " Public Variables"
        public Dictionary<Guid, string> GuestList
        {
            get { return ViewState["Guest"] != null ? (Dictionary<Guid, string>)ViewState["Guest"] : new Dictionary<Guid, string>(); }
            set { ViewState["Guest"] = value; }
        }
        public Dictionary<Guid, long> SmsIds
        {
            get { return ViewState["SmsIds"] != null ? (Dictionary<Guid, long>)ViewState["SmsIds"] : new Dictionary<Guid, long>(); }
            set { ViewState["SmsIds"] = value; }
        }

        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();

        #endregion

        #region " Page Load"
        protected void Page_Load(object sender, EventArgs e)
        {
            playerId = Convert.ToInt64(Session["PlayerId"]);
            IntializeControl();
            string _GroupList = string.Empty;
            if (Session["ADGroupList"] != null)
            {
                _GroupList = Convert.ToString(Session["ADGroupList"]);
            }

            objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (!IsPostBack)
            {

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    if (Convert.ToString(Session["EventState"]).Equals("view", StringComparison.InvariantCultureIgnoreCase))
                    {
                        btnSave.Enabled = btnGuest.Enabled = objGroupPermissionInfo.EVENTBLOCKEDIT_PATRONTICKETSTATUS;
                    }
                }

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAuthentication');", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAlertModalPopup');", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divSuccessModalPopup');", true);
                if (Session["EventId_View"] != null)
                {
                    BindingEventData();
                }
            }
            else
            {
                one = dal.GetUC_X_OverrideTypeList((long)OverRideType.EventBlock)[0];
            }

        }
        #endregion

        #region " Control Events"

        protected void btnAddGuests_Click(object sender, EventArgs e)
        {
            lblerror.Text = "";
            StoreGridValues();
            List<EventSheduleBlock> data = PatronDetailsGridData;
            if (data == null || data.Count == 0)
            {
                lblerror.Text = Localize("NoDataFound");
                return;
            }
            int newGuestTotal = GuestList.Count + 1;
            int quantity = 0;
            int maxAllowed = 0;
            int allowedGuests = 0;
            foreach (var row in data)
            {
                if (row.AllocationCount > 0)
                {
                    quantity = row.AllocationCount;
                    maxAllowed = row.MaxAllowedPerPlayer;
                    allowedGuests = quantity - 1;
                    if (allowedGuests < 0)
                        allowedGuests = 0;
                    if (newGuestTotal > allowedGuests)
                    {
                        lblerror.Text = Localize("lblGuestNotAllowedErrMsg");
                        return;
                    }
                }
            }
            AddGuestControl();
        }

        private void AddGuestControl()
        {
            ucViewPatronDetails ucViewPatronDetails =
               (ucViewPatronDetails)LoadControl("~/Event Management/ucViewPatronDetails.ascx");

            Guid lastKey = Guid.NewGuid();
            tempList = GuestList;

            if (GuestList.Count > 0)
            {
                lastKey = Guid.NewGuid();
            }

            tempList[lastKey] = "ucViewPatronDetails" + lastKey.ToString().Replace('-', '_');
            GuestList = tempList;

            ucViewPatronDetails.ID = GuestList[lastKey];
            pnlAddedGuest.Controls.AddAt(pnlAddedGuest.Controls.Count, ucViewPatronDetails);
        }


        private void IntializeControl()
        {
            int index = 0;
            foreach (var sms in GuestList)
            {
                var userCont = (ucViewPatronDetails)LoadControl("~/Event Management/ucViewPatronDetails.ascx");
                userCont.ID = sms.Value;
                // if (SmsIds.Keys.Any(x => x.Equals(sms.Key)))
                pnlAddedGuest.Controls.AddAt(index, userCont);
                index++;
            }
        }

        private void BindingEventData()
        {

            if (Convert.ToString(Session["EventState"]).Equals(Localize("ViewTxt"), StringComparison.InvariantCultureIgnoreCase))
            {
                List<EventSchedules> lstEventSchedules = new List<EventSchedules>();
                long Eventid = Convert.ToInt64(Session["EventId_View"]);
                long BlockAllocationID = Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]);
                var lstGuestList = _eventBlockManager.GetGuestList(playerId, Eventid, BlockAllocationID);
                lstEventSchedules = _eventBlockManager.GetEventScheduleByEvent(playerId, Eventid, BlockAllocationID);
                if (lstEventSchedules.Count > 0)
                {
                    txtEventName.Text = lstEventSchedules[0].Name;
                    txtEventType.Text = lstEventSchedules[0].EventType;
                    var Startdate1 = lstEventSchedules[0].StartDateTime;
                    txtAddEventStart.Text = Startdate1.ToShortDateString();
                    txtAddStartTime.Text = lstEventSchedules[0].StartDateTime.ToString("hh:mm tt");
                    TextEventCode.Text = lstEventSchedules[0].Code;
                    txtProperty.Text = lstEventSchedules[0].Property;
                    var Enddate1 = lstEventSchedules[0].EndDateTime;
                    txtAddEventEnd.Text = Enddate1.Date.ToShortDateString();
                    txtAddEventEndTime.Text = lstEventSchedules[0].EndDateTime.ToString("hh:mm tt");
                    //existing transactionId field
                    List<EventSheduleBlock> lstEventScheduleBlock = new List<EventSheduleBlock>();
                    lstEventScheduleBlock = lstEventSchedules[0].Transactions;
                    //gridPatronDetails.Columns[3].Hidden = true;
                    if (lstEventScheduleBlock.Count > 0)
                    {
                        hdnAllocationStatus.Value = lstEventScheduleBlock[0].Status.ToString();
                        hdnTranId.Value = lstEventScheduleBlock[0].TransactionId.ToString();
                        PatronDetailsGridData = lstEventScheduleBlock;
                        gridPatronDetailsgrid.DataSource = PatronDetailsGridData;
                        gridPatronDetailsgrid.DataBind();
                        if (gridPatronDetailsgrid.Rows != null && gridPatronDetailsgrid.Rows.Count > 0
                            && lstEventScheduleBlock[0].Status.Equals(Localize("StatusPickedUP"), StringComparison.InvariantCultureIgnoreCase))
                        {
                            //User could not add Guest after picked up status
                            btnGuest.Enabled = false;
                            //User can not change quantity after picked up status
                            foreach (GridViewRow item in gridPatronDetailsgrid.Rows)
                            {
                                TextBox textbox = (TextBox)item.FindControl("txtAllocationCount");
                                textbox.Enabled = false;
                            }
                        }
                    }
                    if (lstGuestList.Count > 0)
                    {

                        Guid lastKey = Guid.NewGuid();
                        int index = 0;
                        if (lstEventScheduleBlock[0].MaxAllowedPerPlayer.Equals(lstEventScheduleBlock[0].AllocationCount))
                        {

                        }
                        foreach (var sms in lstGuestList)
                        {
                            tempList = GuestList;
                            tempList[lastKey] = Localize("UCViewPatronDetails") + lastKey.ToString().Replace('-', '_');
                            GuestList = tempList;
                            var userCont = (ucViewPatronDetails)LoadControl("~/Event Management/ucViewPatronDetails.ascx");
                            userCont.ID = GuestList[lastKey];

                            userCont.BindGuest(sms, hdnAllocationStatus.Value);
                            pnlAddedGuest.Controls.AddAt(index, userCont);
                            tempIds = SmsIds;
                            tempIds.Add(lastKey, 1);
                            SmsIds = tempIds;
                            // userCont.ShowDelete(lastKey);
                            index++;
                            lastKey = Guid.NewGuid();
                        }
                    }
                }
            }
            else
            {
                GridRecord selectedRow = (GridRecord)Session["EventScheduleData"];
                txtEventName.Text = selectedRow.Items[0].Text;
                txtEventType.Text = selectedRow.Items[3].Text;
                var Startdate = Convert.ToDateTime(selectedRow.Items[1].Text);
                txtAddEventStart.Text = Startdate.ToShortDateString();
                txtAddStartTime.Text = Startdate.ToString("hh:mm tt");
                TextEventCode.Text = selectedRow.Items[5].Text;
                txtProperty.Text = selectedRow.Items[4].Text;
                var Enddate = Convert.ToDateTime(selectedRow.Items[2].Text);
                txtAddEventEnd.Text = Enddate.ToShortDateString();
                txtAddEventEndTime.Text = Enddate.ToString("hh:mm tt");
                BindGrid();
            }
        }

        protected void gridPatronDetails_OnInitializeRow(object sender, RowEventArgs e)
        {

        }

        protected void Save_OnClick(object sender, EventArgs e)
        {
            try
            {
                StoreGridValues();
                lblerror.Text = "";
                bool OverrideEntry = false;
                bool rsvpValidation = true;
                List<EventSheduleBlock> data = PatronDetailsGridData;
                if (data == null || data.Count == 0)
                {
                    lblerror.Text = Localize("MinEventBlockReqErrMsg");
                    return;
                }
                long statusVal = 0;
                int AllocationCountVal = 0;
                int MaxAllowed = 0;
                long defaultPropertyID = 1;

                if (Session["DefaultProp"] != null)
                    defaultPropertyID = Convert.ToInt64(Session["DefaultProp"]);

                PlayerRestriction playerRestriction =
                                  PlayerRestriction(playerId, defaultPropertyID,
                                  Restrictions.RsvpEventBlockManagementReservations, _objGroupPermission.DAPOVERRIDE);
                foreach (var item in data)
                {
                    if (item.AllocationCount > 0)
                    {
                        statusVal = item.AllocationStatusID;
                        AllocationCountVal = item.AllocationCount;
                        MaxAllowed = item.MaxAllowedPerPlayer;

                        if (AllocationCountVal > MaxAllowed)
                        {
                            OverrideEntry = true;
                        }

                        int totalNoOfMembers = AllocationCountVal;
                        if (MaxAllowed < totalNoOfMembers && !OverrideEntry)
                        {
                            lblerror.Text = Localize("lblMaxAllowedErrMsg") + MaxAllowed;
                            return;
                        }

                        if (!(statusVal > 0 && AllocationCountVal > 0))
                        {
                            lblerror.Text = Localize("lblMinBlockEventErrMsg");
                            return;
                        }
                    }
                }
                foreach (var item in data)
                {
                    if (item.AllocationCount > 0)
                    {
                        EventBlockCount objList = _eventBlockManager.GetEventBlockCount(item.EventScheduleBlockID);
                        if (Convert.ToString(Session["EventState"]).Equals(Localize("ViewTxt"), StringComparison.InvariantCultureIgnoreCase))
                        {
                            List<EventSchedules> lstEventSchedules = _eventBlockManager.GetEventScheduleByEvent(playerId, item.EventID, Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]));
                            List<EventSheduleBlock> lstEventScheduleBlock = new List<EventSheduleBlock>();
                            lstEventScheduleBlock = lstEventSchedules[0].Transactions;
                            if (lstEventScheduleBlock.Count > 0)
                            {
                                if (playerRestriction.IsRestricted && item.AllocationStatusID == Convert.ToInt64(AllocationStatus.RSVP))
                                {
                                    lblerror.Text = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE,
                                        playerRestriction.ExclusionPlan?.ExclusionPlanName ?? "");
                                    rsvpValidation = false;
                                    return;
                                }

                                if (lstEventScheduleBlock[0].AllocationStatusID == Convert.ToInt64(AllocationStatus.PickedUp) || lstEventScheduleBlock[0].AllocationStatusID == Convert.ToInt64(AllocationStatus.RSVP) ||
                                    lstEventScheduleBlock[0].AllocationStatusID == Convert.ToInt64(AllocationStatus.NoShow))
                                {
                                    objList.EventBlockLimit = (objList.EventBlockLimit - objList.BlockAllocated) + lstEventScheduleBlock[0].AllocationCount;
                                    if (objList.EventBlockLimit < item.AllocationCount)
                                    {
                                        lblerror.Text = Localize("lblSeatNotAvailErrMsg");
                                        rsvpValidation = false;
                                        return;
                                    }
                                }
                                else
                                {
                                    if (objList.EventBlockLimit <= objList.PickedUp ||
                                                                    (item.AllocationStatusID != Convert.ToInt64(AllocationStatus.Waitlist) &&
                                                                     objList.EventBlockLimit < (item.AllocationCount + objList.BlockAllocated)))
                                    {
                                        lblerror.Text = Localize("lblSeatNotAvailErrMsg");
                                        rsvpValidation = false;
                                        return;
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (objList.EventBlockLimit <= objList.PickedUp ||
                                (item.AllocationStatusID != Convert.ToInt64(AllocationStatus.Waitlist) &&
                                 objList.EventBlockLimit < (item.AllocationCount + objList.BlockAllocated)))
                            {
                                lblerror.Text = Localize("lblSeatNotAvailErrMsg");
                                rsvpValidation = false;
                                return;
                            }
                        }
                    }
                }

                if (OverrideEntry)
                {
                    if (objGroupPermissionInfo.EBM_EVENTBLOCKOVERAGE)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "AlertModalPopup", "AlertModalPopup('Validate');", true);
                    }
                    else
                    {
                        lblerror.Text = Localize("lblTicketAmtExceedErrMsg");
                    }
                    return;
                }

                if (rsvpValidation)
                {
                    ucOverride1.OverrideTypeID = (long)OverRideType.EBMUpdateStatus;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp('divUpdateStatus');", true);
                    if (ucOverride1.ShowUI)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthenticationPopup", "AuthenticationPopup('Authorization');", true); //need to validate
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SaveButton_click", "ViewPatronDetails", ex.Message);
            }
        }


        private long GetStatusValue(string statusName)
        {

            switch (statusName)
            {
                case "RSVP":
                    return Convert.ToInt64(AllocationStatus.RSVP);
                case "Picked Up":
                    return Convert.ToInt64(AllocationStatus.PickedUp);
                case "No Show":
                    return Convert.ToInt64(AllocationStatus.NoShow);
                case "Cancelled":
                    return Convert.ToInt64(AllocationStatus.Cancelled);
                case "Waitlist":
                    return Convert.ToInt64(AllocationStatus.Waitlist);
                case "Invited":
                    return Convert.ToInt64(AllocationStatus.Invited);
                case "Accepted":
                    return Convert.ToInt64(AllocationStatus.Accepted);
                case "Declined":
                    return Convert.ToInt64(AllocationStatus.Declined);
                default:
                    return Convert.ToInt64(AllocationStatus.Invited);
            }
        }
        private bool SaveData()
        {
            decimal totalAmountToCharged = 0;
            long defaultPropertyID = 1;

            if (Session["DefaultProp"] != null)
                defaultPropertyID = Convert.ToInt64(Session["DefaultProp"]);

            try
            {
                List<EventSheduleBlock> data = PatronDetailsGridData;

                if (data != null && data.Count > 0)
                {

                    var objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    string strUserName = Convert.ToString(objSessionInfo.LoginName);
                    long statusVal = 0;
                    int AllocationCountVal = 0;
                    long Scheduleid = 0;
                    foreach (var row in data)
                    {
                        if (row.AllocationCount > 0)
                        {
                            statusVal = row.AllocationStatusID;
                            AllocationCountVal = row.AllocationCount;
                            Scheduleid = row.EventScheduleBlockID;

                            _lstBlockDetails = _eventBlockManager.GetEventBlocks(playerId, Convert.ToInt64(AllocationStatus.PickedUp).ToString());

                            // CASE 1: Already Picked Up and trying to pick again for same block
                            if (_lstBlockDetails != null &&
                                _lstBlockDetails.FirstOrDefault(x =>
                                    x.BlockAllocationID.ToString() == Session[BLOCK_ALLOCATION_ID]?.ToString() &&
                                    statusVal == Convert.ToInt64(AllocationStatus.PickedUp)) != null &&
                                    Convert.ToString(Session["EventState"]).Equals(Localize("ViewTxt"), StringComparison.InvariantCultureIgnoreCase))
                            {
                                lblerror.Text = Resource.TICKET_PICKED_UP_ERROR;

                                var values = pnlAddedGuest.Controls.OfType<ucViewPatronDetails>().ToList();
                                _eventBlockManager.DeleteBlockAllocationGuest(Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]));
                                values.ForEach(x => x.Save(Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]), strUserName));
                            }

                            // CASE 2: Update allocation in View Mode (existing record)
                            else if (statusVal > 0 && AllocationCountVal > 0 &&
                                    Session[BLOCK_ALLOCATION_ID] != null &&
                                    Convert.ToString(Session["EventState"]).Equals(Localize("ViewTxt"), StringComparison.InvariantCultureIgnoreCase))
                            {
                                PlayerRestriction playerRestriction =
                                    PlayerRestriction(playerId, defaultPropertyID,
                                    Restrictions.RsvpEventBlockManagementReservations, _objGroupPermission.DAPOVERRIDE);

                                if (statusVal == Convert.ToInt64(AllocationStatus.RSVP) && playerRestriction.IsRestricted)
                                {
                                    lblerror.Text = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE,
                                        playerRestriction.ExclusionPlan?.ExclusionPlanName ?? "");
                                }
                                else
                                {
                                    var values = pnlAddedGuest.Controls.OfType<ucViewPatronDetails>().ToList();

                                    if (!hdnAllocationStatus.Value.Equals(Localize("StatusPickedUP"), StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        _eventBlockManager.DeleteBlockAllocationGuest(Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]));
                                        values.ForEach(x => x.Save(Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]), strUserName));
                                    }

                                    totalAmountToCharged = _eventBlockManager.UpdateBlockAllocation(
                                        Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]),
                                        statusVal,
                                        AllocationCountVal,
                                        strUserName
                                    );
                                }
                            }

                            // CASE 3: Insert new allocation
                            else if (statusVal > 0 && AllocationCountVal > 0 && Scheduleid > 0)
                            {

                                Session[BLOCK_ALLOCATION_ID] = _eventBlockManager.InsertBlockAllocation(
                                    Convert.ToInt64(Session["PlayerId"]),
                                    Scheduleid,
                                    statusVal,
                                    AllocationCountVal,
                                    strUserName,
                                    defaultPropertyID
                                );
                                var values = pnlAddedGuest.Controls.OfType<ucViewPatronDetails>().ToList();

                                _eventBlockManager.DeleteBlockAllocationGuest(Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]));
                                values.ForEach(x => x.Save(Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]), strUserName));
                            }
                            // OFFER LOGIC
                            string[] statusWithOffer = { "Picked Up", "Accepted", "RSVP" };
                            List<EventBlockDetail> lstBlockDetails = _eventBlockManager.GetEventBlockDetail(Scheduleid);
                            PatronOffer patronOffer = CreatePatronOfferObj(lstBlockDetails, defaultPropertyID);
                            OfferInsertPlayer offerInsertPlayer = new OfferInsertPlayer();
                            if (Convert.ToString(Session["EventState"]).Equals(Localize("ViewTxt"), StringComparison.InvariantCultureIgnoreCase))
                            {

                                if (!statusWithOffer.Contains(hdnAllocationStatus.Value) && (statusVal == Convert.ToInt64(AllocationStatus.RSVP) || statusVal == Convert.ToInt64(AllocationStatus.PickedUp) || statusVal == Convert.ToInt64(AllocationStatus.Accepted)))
                                {
                                    if (patronOffer != null)
                                    {
                                        List<OfferInsertPlayer> lPlayerIds = new List<OfferInsertPlayer>();
                                        offerInsertPlayer.PlayerId = playerId;
                                        lPlayerIds.Add(offerInsertPlayer);
                                        patronOffer.PlayerIds = ConversionHelper.ToDataTable(lPlayerIds);

                                        DataSet dsResult = _objOffer.AssignSameOffertoMultiplePatron(patronOffer);
                                        if (dsResult != null && dsResult.Tables != null && dsResult.Tables[0].Rows.Count > 0)
                                        {
                                            ErrorLogHelper.LogPlayerOfferInsertErrors(dsResult);
                                        }
                                    }
                                }
                                else if (statusWithOffer.Contains(hdnAllocationStatus.Value) && (statusVal == Convert.ToInt64(AllocationStatus.NoShow) || statusVal == Convert.ToInt64(AllocationStatus.Cancelled) || statusVal == Convert.ToInt64(AllocationStatus.Declined)))
                                {
                                    List<OfferRemovePlayer> lPlayerIds = new List<OfferRemovePlayer>();
                                    OfferRemovePlayer offerRemovePlayer = new OfferRemovePlayer();
                                    offerRemovePlayer.PlayerId = playerId;
                                    lPlayerIds.Add(offerRemovePlayer);

                                    DataTable dtPlayerIds = ConversionHelper.ToDataTable(lPlayerIds);
                                    DataTable dtGroupMasterIds = new DataTable();
                                    dtGroupMasterIds.Columns.Add("GroupMasterID", typeof(int));

                                    DataSet dsResult = _objOffer.RemoveOfferFromMultiPlePlayers(
                                        lstBlockDetails[0].OfferID,
                                        dtPlayerIds,
                                        objSessionInfo.LoginName,
                                        defaultPropertyID,
                                        objSessionInfo.LoginName,
                                        "EventBlock",
                                        Request.UserHostAddress,
                                        Session["AuthComments"] as string,
                                        FormDAL.longornull(Session["AuthReason"]),
                                        (int)OverRideType.DeleteOffer,
                                        lstBlockDetails[0].EventScheduleBlockID,
                                        dtGroupMasterIds
                                    );

                                    if (dsResult?.Tables?[0]?.Rows.Count > 0)
                                        ErrorLogHelper.LogPlayerOfferRemovalErrors(dsResult, lstBlockDetails[0].OfferName);
                                }

                            }
                            else
                            {
                                if (statusVal == Convert.ToInt64(AllocationStatus.RSVP) || statusVal == Convert.ToInt64(AllocationStatus.PickedUp) || statusVal == Convert.ToInt64(AllocationStatus.Accepted))
                                {
                                    if (patronOffer != null)
                                    {
                                        List<OfferInsertPlayer> lPlayerIds = new List<OfferInsertPlayer>();
                                        offerInsertPlayer.PlayerId = playerId;
                                        lPlayerIds.Add(offerInsertPlayer);
                                        patronOffer.PlayerIds = ConversionHelper.ToDataTable(lPlayerIds);

                                        DataSet dsResult = _objOffer.AssignSameOffertoMultiplePatron(patronOffer);
                                        if (dsResult != null && dsResult.Tables != null && dsResult.Tables[0].Rows.Count > 0)
                                        {
                                            ErrorLogHelper.LogPlayerOfferInsertErrors(dsResult);
                                        }
                                    }
                                }

                            }
                            if (totalAmountToCharged > 0)
                            {
                                decimal amountTobeDeducted = 0;
                                long parentTransId = 0;

                                if (statusVal.Equals(Convert.ToInt64(AllocationStatus.PickedUp)))
                                {
                                    amountTobeDeducted = totalAmountToCharged;
                                }
                                else if (statusVal != Convert.ToInt64(AllocationStatus.PickedUp))
                                {
                                    amountTobeDeducted = totalAmountToCharged;
                                    if (Math.Sign(amountTobeDeducted).Equals(1))
                                        parentTransId = Convert.ToInt64(hdnTranId.Value);
                                }

                                long transactionId = GetAdjustmentDoneAfterDBSuccess(amountTobeDeducted, out string errorMsg, parentTransId);

                                if (!string.IsNullOrEmpty(errorMsg))
                                {
                                    lblerror.Text = errorMsg;
                                    lblerror.ForeColor = System.Drawing.Color.Red;

                                    _eventBlockManager.UpdateBlockAllocation(
                                        Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]),
                                        GetStatusValue(hdnAllocationStatus.Value),
                                        AllocationCountVal,
                                        Convert.ToString(objSessionInfo.LoginName));

                                    return false;
                                }

                                if (transactionId > 0)
                                {
                                    _eventBlockManager.UpdateBlockAllocation(
                                        Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]),
                                        statusVal,
                                        AllocationCountVal,
                                        Convert.ToString(objSessionInfo.LoginName),
                                        transactionId);
                                }
                                else
                                {
                                    lblerror.Text = "Bucket Limit exceeded for the transaction.";
                                    lblerror.ForeColor = System.Drawing.Color.Red;

                                    _eventBlockManager.UpdateBlockAllocation(
                                        Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]),
                                        GetStatusValue(hdnAllocationStatus.Value),
                                        AllocationCountVal,
                                        Convert.ToString(objSessionInfo.LoginName));

                                    return false;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ViewPatronDetails", ex.Message);
            }
            return true;
        }
        private PatronOffer CreatePatronOfferObj(List<EventBlockDetail> lstBlockDetails, long defaultPropertyID)
        {
            PatronOffer patronOffer = null;

            DataSet dsOfferDetail = _objOffer.GetOfferDetail(0, lstBlockDetails[0].OfferID, "");
            objSessionInfo = (SessionInfo)Session["UserSessionData"];

            if (dsOfferDetail != null && dsOfferDetail.Tables[0] != null && dsOfferDetail.Tables[0].Rows.Count > 0)
            {
                DataRow offer = dsOfferDetail.Tables[0].Rows[0];
                if (SafeDataUtil.SafeBool(offer["IsPrivate"].ToString()) && !_objGroupPermission.VIEWASSIGNPLAYERPRIVATEOFFER)
                    return null;

                patronOffer = new PatronOffer();
                propGroupManager = new PropertyGroupManager();
                patronOffer.OfferName = lstBlockDetails[0].OfferName;
                patronOffer.OfferType = SafeDataUtil.SafeString(offer["OfferType"]);
                patronOffer.ExpirationDate = SafeDataUtil.SafeDateTime(offer["Expiration"]);
                patronOffer.Amount = SafeDataUtil.SafeDecimal(offer["GrossAmount"]);
                patronOffer.OfferMasterId = lstBlockDetails[0].OfferID;
                patronOffer.TransactionDate = DateTime.Now;
                patronOffer.Quantity = SafeDataUtil.SafeLong(offer["Quantity"]);
                patronOffer.Status = 1;
                patronOffer.UserId = objSessionInfo.LoginName;
                patronOffer.AuthorizerId = objSessionInfo.LoginName;
                patronOffer.SourcePropertyId = defaultPropertyID;
                ITimeZoneWrapper _timeZoneWrapper = new TimeZoneWrapper();
                patronOffer.GamingDate = _timeZoneWrapper.GetPropertyGamingDate(patronOffer.SourcePropertyId.Value, DateTimeOffset.Now);
                patronOffer.AssignmentSource = "EventBlock";
                patronOffer.IPAddress = Request.UserHostAddress;
                patronOffer.OverrideTypeId = (int)OverRideType.AddOffer;
                patronOffer.Comments = Session["AuthComments"] as string;
                patronOffer.PasswordUsed = true;
                patronOffer.ReasonId = FormDAL.longornull(Session["AuthReason"]);
            }
            return patronOffer;
        }


        protected void btnProceed_OnClick(object sender, EventArgs e)
        {
            Session["Invalidpassword"] = string.Empty;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAlertModalPopup');", true);
            ucOverride1.OverrideTypeID = (long)OverRideType.EventBlock;
            if (ucOverride1.ShowUI)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthenticationPopup", "AuthenticationPopup('Authorization');", true);
                updPnlAuthenticate.Update();
            }
        }

        protected void btnProceedCancel_OnClick(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAlertModalPopup');", true);

            Session["Invalidpassword"] = string.Empty;
        }

        protected void ucOverride1_OnCancel(object sender, EventArgs e)
        {
            ucOverride1.OverrideTypeID = (long)OverRideType.EBMUpdateStatus;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp('divAuthentication');", true);
        }
        protected void ucOverride1_OnOK(object sender, OverrideEventArgs e)
        {
            try
            {
                StoreGridValues();
                bool rsvpValidation = true;

                if ((string)Session["Invalidpassword"] != Localize("InvalidPwdTxt"))
                {
                    List<EventSheduleBlock> data = PatronDetailsGridData;

                    if (data != null && data.Count > 0)
                    {
                        foreach (var item in data)
                        {
                            if (item.AllocationCount > 0)
                            {
                                EventBlockCount objList = _eventBlockManager.GetEventBlockCount(item.EventScheduleBlockID);

                                if (Convert.ToString(Session["EventState"]).Equals(Localize("ViewTxt"), StringComparison.InvariantCultureIgnoreCase))
                                {
                                    List<EventSchedules> lstEventSchedules = _eventBlockManager.GetEventScheduleByEvent(playerId, item.EventID, Convert.ToInt64(Session[BLOCK_ALLOCATION_ID]));
                                    List<EventSheduleBlock> lstEventScheduleBlock = new List<EventSheduleBlock>();
                                    lstEventScheduleBlock = lstEventSchedules[0].Transactions;
                                    if (lstEventScheduleBlock.Count > 0)
                                    {
                                        if (lstEventScheduleBlock[0].AllocationStatusID == Convert.ToInt64(AllocationStatus.PickedUp) || lstEventScheduleBlock[0].AllocationStatusID == Convert.ToInt64(AllocationStatus.RSVP) ||
                                            lstEventScheduleBlock[0].AllocationStatusID == Convert.ToInt64(AllocationStatus.NoShow))
                                        {
                                            objList.EventBlockLimit = (objList.EventBlockLimit - objList.BlockAllocated) + lstEventScheduleBlock[0].AllocationCount;
                                            if (objList.EventBlockLimit < item.AllocationCount)
                                            {
                                                lblerror.Text = Localize("lblSeatNotAvailErrMsg");
                                                rsvpValidation = false;
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            if (objList.EventBlockLimit <= objList.PickedUp ||
                                (item.AllocationStatusID != Convert.ToInt64(AllocationStatus.Waitlist) &&
                                 objList.EventBlockLimit < (item.AllocationCount + objList.BlockAllocated)))
                                            {
                                                lblerror.Text = Localize("lblSeatNotAvailErrMsg");
                                                rsvpValidation = false;
                                                return;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (objList.EventBlockLimit <= objList.PickedUp ||
                                        (item.AllocationStatusID != Convert.ToInt64(AllocationStatus.Waitlist) &&
                                         objList.EventBlockLimit < (item.AllocationCount + objList.BlockAllocated)))
                                    {
                                        lblerror.Text = Localize("lblSeatNotAvailErrMsg");
                                        rsvpValidation = false;
                                        return;
                                    }
                                }
                            }
                        }
                    }

                    if (rsvpValidation)
                    {
                        bool isSaved = SaveData();

                        if (!isSaved)
                            return;

                        ScriptManager.RegisterStartupScript(
                            Page, this.GetType(),
                            "HideAuth",
                            "HideModelPopUp('divAuthentication');",
                            true);

                        ScriptManager.RegisterStartupScript(
                            Page, this.GetType(),
                            "SuccessModalPopup",
                            "SuccessModalPopup('Success');",
                            true);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ucOverride1_OnOK", GetType().Name, ex.Message);
            }
        }


        protected void btnSuccesOk_OnClick(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Tag_ViewBlock"]) == "ViewBlock")
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("SuccessTxt"), "Success1();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("SuccessTxt"), "Success();", true);
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divSuccessModalPopup');", true);
        }

        protected void gridPatronDetails_OnDataFiltering(object sender, FilteringEventArgs e)
        {
            BindGrid();
        }

        protected void gridPatronDetailsgrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var lstEventScheduleBlock = _eventBlockManager.GetEventSheduleBlock(Convert.ToInt64(Session["EventId_View"]));
                if (lstEventScheduleBlock.Count > 0)
                {
                    DropDownList ddlstatus = e.Row.FindControl("ddlstatus") as DropDownList;
                    TextBox txtAllocationCount = e.Row.FindControl("txtAllocationCount") as TextBox;
                    Label lblStatus = e.Row.FindControl("lblStatus") as Label;

                    if (ddlstatus != null)
                    {
                        ddlstatus.DataSource = lstEventScheduleBlock[0].AllocationStatus;
                        ddlstatus.DataTextField = "AllocationStatus";
                        ddlstatus.DataValueField = "AllocationStatusID";
                        ddlstatus.DataBind();
                        ddlstatus.Items.Insert(0, new ListItem(""));

                        if (!string.IsNullOrEmpty(lblStatus?.Text))
                        {
                            var item = ddlstatus.Items.FindByText(lblStatus.Text);
                            if (item != null)
                                item.Selected = true;
                        }

                        if (Convert.ToString(Session["EventState"]).Equals(Localize("ViewTxt"), StringComparison.InvariantCultureIgnoreCase))
                        {
                            ddlstatus.Enabled = objGroupPermissionInfo.EVENTBLOCKEDIT_PATRONTICKETSTATUS;
                        }
                    }

                    if (txtAllocationCount != null)
                    {
                        if (!string.IsNullOrEmpty(txtAllocationCount.Text))
                        {
                            int value;
                            if (int.TryParse(txtAllocationCount.Text, out value))
                                txtAllocationCount.Text = value.ToString();
                        }

                        if (Convert.ToString(Session["EventState"]).Equals(Localize("ViewTxt"), StringComparison.InvariantCultureIgnoreCase))
                        {
                            txtAllocationCount.Enabled = objGroupPermissionInfo.EVENTBLOCKEDIT_PATRONTICKETSTATUS;
                        }
                    }
                    if (!IsBucketExpiredOrValid())
                    {
                        lblerror.Text = "Associated bucket is not valid, Can't change the ticket staus.";
                        ddlstatus.Enabled = false;
                        btnSave.Enabled = false;
                        btnGuest.Enabled = false;
                    }
                }
            }
        }


        protected void gridPatronDetailsgrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            StoreGridValues();
            gridPatronDetailsgrid.PageIndex = e.NewPageIndex;
            gridPatronDetailsgrid.DataSource = PatronDetailsGridData;
            gridPatronDetailsgrid.DataBind();
        }

        #endregion

        #region " Private methods"

        private void SetPreviousData(int rowsCount, int colsCount)
        {
            Table table = (Table)this.Page.FindControl("phAddGuests").FindControl("tblAddGuests");
            if (table != null)
            {
                for (int rowCounter = 0; rowCounter < rowsCount; rowCounter++)
                {
                    for (int columnCounter = 0; columnCounter < colsCount; columnCounter++)
                    {
                        TextBox tb = (TextBox)table.Rows[rowCounter].Cells[columnCounter].FindControl("TextBoxRow_" + rowCounter + "Col_" + columnCounter);
                        if (tb != null)
                        {
                            tb.Text = Request.Form["TextBoxRow_" + rowCounter + "Col_" + columnCounter];
                        }
                    }
                }
            }
        }

        private void GenerateTable(int rowCount, int columnCount)
        {
            for (int rowCounter = 0; rowCounter <= rowCount; rowCounter++)
            {
                TableRow row = new TableRow();
                row.ID = "Row_" + rowCounter;
                for (int columnCounter = 0; columnCounter < columnCount; columnCounter++)
                {
                    TableCell cell = new TableCell();
                    TextBox textBox = new TextBox();
                    textBox.Attributes.Add(Localize("StyleTxt"), Localize("StyleTable"));
                    textBox.ID = "TextBoxRow_" + rowCounter + "Col_" + columnCounter;
                    cell.Controls.Add(textBox);
                    row.Cells.Add(cell);
                }
                //tblAddGuests.Rows.Add(row);
            }
            SetPreviousData(rowCount, columnCount);
        }

        private void BindGrid()
        {
            List<EventSheduleBlock> lstEventScheduleBlock = new List<EventSheduleBlock>();
            lstEventScheduleBlock = _eventBlockManager.GetEventSheduleBlock(Convert.ToInt64(Session["EventId_View"]));
            if (lstEventScheduleBlock.Count > 0)
            {
                PatronDetailsGridData = lstEventScheduleBlock;
                gridPatronDetailsgrid.DataSource = lstEventScheduleBlock;
                gridPatronDetailsgrid.DataBind();

            }
            else
            {
                PatronDetailsGridData = new List<EventSheduleBlock>();
                gridPatronDetailsgrid.DataSource = null;
                gridPatronDetailsgrid.DataBind();
            }
        }
        private void StoreGridValues()
        {
            List<EventSheduleBlock> data = PatronDetailsGridData;

            foreach (GridViewRow row in gridPatronDetailsgrid.Rows)
            {
                HiddenField hdn = (HiddenField)row.FindControl("hdnEventScheduleBlockID");
                long id = Convert.ToInt64(hdn.Value);

                var item = data.FirstOrDefault(x => x.EventScheduleBlockID == id);
                if (item != null)
                {
                    TextBox txt = (TextBox)row.FindControl("txtAllocationCount");
                    DropDownList ddl = (DropDownList)row.FindControl("ddlstatus");

                    item.AllocationCount = Convert.ToInt32(txt.Text);
                    item.Status = ddl.SelectedItem.Text;
                    item.AllocationStatusID = (ddl.SelectedValue != null && ddl.SelectedValue != "" && ddl.SelectedValue != null) ? Convert.ToInt64(ddl.SelectedValue) : 0;
                }
            }

            PatronDetailsGridData = data;
        }


        private long GetAdGroupId()
        {
            long adGroupId = 0;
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
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo
                            {
                                GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString()),
                                GroupName = row.ItemArray.GetValue(1).ToString()
                            };
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }
            if (adGroupList != null && adGroupList.Any())
            {
                string[] ADsGroupList = objSessionInfo.ADGroups.TrimEnd(',').Split(',');
                foreach (string AdGroup in ADsGroupList)
                {
                    var adGroup = adGroupList.Where(x => x.GroupName == AdGroup).FirstOrDefault();
                    if (adGroup != null)
                    {
                        adGroupId = adGroup.GroupId;
                        break;
                    }
                }
            }
            return adGroupId;
        }

        private long GetAdjustmentDoneAfterDBSuccess(decimal adjustmentAmount, out string errorMsg, long parentTransactionId = 0)
        {
            long resultTransactionId = 0;
            errorMsg = string.Empty;
            try
            {
                if (Session["BucketViewIdForCharge"] == null ||
                    Session["DefaultProp"] == null ||
                    Session["PlayerId"] == null ||
                    Session["PropertyIdBasedOnEvent"] == null)
                {
                    errorMsg = "Invalid session object!!!";
                    ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, errorMsg);
                }
                else
                {
                    if (parentTransactionId != 0)
                    {
                        var voidcomp = new CompIssueReversal()
                        {
                            Amount = (Math.Abs(adjustmentAmount) > 0) ? (int?)null : 0,
                            BucketViewId = Convert.ToInt32(Session["BucketViewIdForCharge"]),
                            DefaultPropertyId = Convert.ToInt64(Session["DefaultProp"]),
                            InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                            OverrideTypeId = (long)OverRideType.EventBlock,
                            ParentTransactionId = parentTransactionId,
                            PlayerId = Convert.ToInt64(Session["PlayerId"]),
                            UserId = SessionUserId,
                            ReasonId = null,
                            Comments = null,
                            TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.EventBlock
                        };
                        List<CompIssueReversal> voidRequest = new List<CompIssueReversal>();
                        voidRequest.Add(voidcomp);

                        (bool isSuccess, string message, long transactionId) = BucketApiHandler.ApiAccess.VoidComp(playerId, voidRequest);

                        if (isSuccess && string.IsNullOrEmpty(message) && !transactionId.Equals(0))
                        {
                            resultTransactionId = transactionId;
                        }
                        else
                        {
                            ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, Localize("PlayerTransFailErrMsg") + playerId.ToString(), message);
                            errorMsg = message;
                        }
                    }
                    else
                    {
                        var redeemRequestMessage = GetTransactionRequestForRedeemption(
                            Convert.ToInt32(Session["BucketViewIdForCharge"]),
                            Convert.ToInt64(Session["PlayerId"]),
                            Convert.ToInt64(Session["DefaultProp"]),
                            DateTime.Now,
                            adjustmentAmount,
                            DateTime.MinValue,
                            InterfacesEnum.OasisLoyaltyWeb.Description(),
                            TransactionTypesEnum.Redeem,
                            TransactionInitiatorsEnum.EventBlock,
                            Convert.ToInt32(Session["LoginUserId"]));

                        PublishHelper publishHelper = new PublishHelper();
                        (long transactionId, bool isSuccess) = publishHelper.PublishMessageForRedeemption(redeemRequestMessage, SessionUserId, out string errorMessage);

                        if (string.IsNullOrWhiteSpace(errorMessage) && !transactionId.Equals(0))
                        {
                            resultTransactionId = transactionId;
                        }
                        else
                        {
                            ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, Localize("PlayerTransFailErrMsg") + playerId.ToString(), errorMessage);
                            errorMsg = errorMessage;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return resultTransactionId;
        }

        /// <summary>
        /// Players the restriction.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="overrideRestriction">if set to <c>true</c> [override restriction].</param>
        /// <returns></returns>
        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        #endregion " Private methods"

        #region " Is Bucket Valid "
        private bool IsBucketExpiredOrValid()
        {
            if (Session["BucketViewIdForCharge"] == null)
            {
                return true;
            }
            else
            {
                List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> allBucketViews = BucketApiHandler.ApiAccess.GetAllBucketViews().Where(bv => bv.IsActive).ToList();
                List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews().Where(bv => bv.Id.Equals(Convert.ToInt32(Session["BucketViewIdForCharge"]))).ToList();

                if (ValidateBucketViews(extendedBucketViewList, allBucketViews).Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        private List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList,
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> allBucketViews)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;
            extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);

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

            defaultbucketviews = allBucketViews.CheckBucketViewPermission(defaultbucketviews, adGroupList);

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
            });

            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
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

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            var bucketStatuses = new[] { BucketStatus.Started, BucketStatus.NotStarted, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        private PointInfo GetTransactionRequestForRedeemption(int bucketViewId, long playerId, long propertyId, DateTimeOffset transactionDate,
            decimal amount, DateTime gamingDate, string interfaceName, TransactionTypesEnum transactionTypeId,
            TransactionInitiatorsEnum transactionInitiatorId, int userId)
        {
            PointInfo bucketTransaction = new PointInfo()
            {
                BucketViewId = bucketViewId,
                PlayerId = playerId,
                PropertyId = propertyId,
                TransactionDTO = transactionDate,
                Amount = amount,
                GamingDate = gamingDate,
                InterfaceName = interfaceName,
                TransactionTypeId = transactionTypeId,
                TransactionInitiatorId = transactionInitiatorId,
                UserId = userId
            };

            return bucketTransaction;
        }

        #endregion
    }
}
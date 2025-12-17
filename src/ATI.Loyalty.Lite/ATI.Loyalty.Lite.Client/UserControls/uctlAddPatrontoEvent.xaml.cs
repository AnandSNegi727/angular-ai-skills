using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Point;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ATI.Loyalty.Lite.Business.PlayerArchiveModels;
using System.Data;
namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlAddPatrontoEvent.xaml
    /// </summary>
    public partial class uctlAddPatrontoEvent : UserControl
    {
        #region Constants
        private const string UPDATE_TICKET_STATUS_PERMISSION = "SC_EVENTBLOCKEDIT_PATRONTICKETSTATUS";
        private const string VIEWASSIGNPLAYERPRIVATEOFFERPERMISSION = "SC_VIEWASSIGNPLAYERPRIVATEOFFER";
        private const string TICKETS_PICKUP_ACCESS_DENIED = "Access Denied. You do not have appropriate permission.";
        private const string RSVP_STATUS = "RSVP";
        #endregion
        /// <summary>
        /// The clientmanger
        /// </summary>
        ClientManager clientmanger = new ClientManager();
        /// <summary>
        /// The temporary list
        /// </summary>
        private Dictionary<int, string> tempList = new Dictionary<int, string>();
        /// <summary>
        /// The patronto event entity
        /// </summary>
        private Dictionary<int, string> PatrontoEventEntity = new Dictionary<int, string>();
        /// <summary>
        /// Gets or sets the patronto event list.
        /// </summary>
        /// <value>The patronto event list.</value>
        public Dictionary<int, string> PatrontoEventList
        {
            get { return PatrontoEventEntity != null ? (Dictionary<int, string>)PatrontoEventEntity : new Dictionary<int, string>(); }
            set { PatrontoEventEntity = value; }
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlAddPatrontoEvent"/> class.
        /// </summary>
        public uctlAddPatrontoEvent()
        {
            InitializeComponent();
        }
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager clientManager = new ClientManager();
        /// <summary>
        /// The stasus value
        /// </summary>
        private long statusVal = 0;
        /// <summary>
        /// The allocation count value
        /// </summary>
        private int AllocationCountVal = 0;
        /// <summary>
        /// The maximum allowed
        /// </summary>
        private long MaxAllowed = 0;
        /// <summary>
        /// The scheduleid
        /// </summary>
        private long Scheduleid = 0;
        /// <summary>
        /// Handles the CalendarClosed event of the EventEnd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void EventEnd_CalendarClosed(object sender, RoutedEventArgs e)
        {

        }
        /// <summary>
        /// Handles the Click event of the CloseButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent CloseButton_Click -->" + ex.Message);
            }
        }
        /// <summary>
        /// Binds the patron grid.
        /// </summary>
        private void BindPatronGrid()
        {
            try
            {
                if (ClientManager.EventDetailMove != "event")
                {
                    List<EventSheduleBlock> lstEventScheduleBlock = new List<EventSheduleBlock>();
                    lstEventScheduleBlock = clientManager.GetEventSheduleBlock(ClientManager.EventID);
                    if (lstEventScheduleBlock.Count > 0)
                        PatronxamGrid.ItemsSource = lstEventScheduleBlock;
                    else
                        PatronxamGrid.ItemsSource = null;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent BindPatronGrid -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the CalendarClosed event of the EventStart control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void EventStart_CalendarClosed(object sender, RoutedEventArgs e)
        {

        }

        /// <summary>
        /// Handles the OnLoaded event of the UctlAddPatrontoEvent control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UctlAddPatrontoEvent_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                DialogTitleLabel.Text = string.Format("{0} - {1}", Convert.ToString(ClientManager.AccountDetails.PlayerName), Convert.ToString(ClientManager.AccountDetails.UniversalId));
                ClientManager.EventGuestPlayerIDs = String.Empty;
                BindEventData();
                BindPatronGrid();
                ResetControl();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent UctlAddPatrontoEvent_OnLoaded -->" + ex.Message);
            }
        }
        /// <summary>
        /// Resets the control.
        /// </summary>
        private void ResetControl()
        {
            Guestbutton.Visibility = Visibility.Visible;
            Savebutton.Visibility = Visibility.Visible;
            PatronxamGrid.IsEnabled = true;
        }
        /// <summary>
        /// Binds the event data.
        /// </summary>
        private void BindEventData()
        {
            try
            {
                var lstGuestList = clientmanger.GetGuestList(ClientManager.AccountDetails.PlayerId, ClientManager.EventID, ClientManager.BlockAllocationID);
                if (ClientManager.EventDetailMove != "event")
                {
                    EventNameTextBox.Text = ClientManager.EventScheduleDetail.Name;
                    EventTypeTextBox.Text = ClientManager.EventScheduleDetail.EventType;
                    var Startdate = ClientManager.EventScheduleDetail.StartDateTime;
                    EventStart.Text = Startdate.Date.ToString();
                    EventStartTime.Text = ClientManager.EventScheduleDetail.StartDateTime.ToString("hh:mm tt");
                    EventCodeTextBox.Text = ClientManager.EventScheduleDetail.Code;
                    PropertyTextBox.Text = ClientManager.EventScheduleDetail.Property;
                    var Enddate = ClientManager.EventScheduleDetail.EndDateTime;
                    EventEnd.Text = Enddate.Date.ToString();
                    EventEndTime.Text = ClientManager.EventScheduleDetail.EndDateTime.ToString("hh:mm tt");
                    int lastKey = 1;
                    if (lstGuestList.Count > 0)
                    {
                        stkpnlUniversalId.Children.Clear();
                        foreach (var guest in lstGuestList)
                        {
                            var userContAdd = new uctlEventScheduleBlockUniversalId();
                            tempList = PatrontoEventList;
                            tempList[lastKey] = "ucPlauctlEventScheduleBlockUniversalIdyerAddress" + lastKey;
                            PatrontoEventList = tempList;
                            userContAdd.Name = PatrontoEventList[lastKey];
                            userContAdd.BindGuest(guest);
                            userContAdd.ResetControl();
                            stkpnlUniversalId.Children.Add(userContAdd);
                            lastKey++;
                        }
                    }
                    else
                    {
                        stkpnlUniversalId.Children.Clear();
                    }
                }
                else
                {
                    List<EventSchedule> lstEventSchedules = new List<EventSchedule>();

                    lstEventSchedules = clientmanger.GetEventScheduleByEvent(ClientManager.AccountDetails.PlayerId, ClientManager.EventID, ClientManager.BlockAllocationID);
                    if (lstEventSchedules.Count > 0)
                    {
                        EventNameTextBox.Text = lstEventSchedules[0].Name;
                        EventTypeTextBox.Text = lstEventSchedules[0].EventType;
                        var Startdate = lstEventSchedules[0].StartDateTime;
                        EventStart.Text = Startdate.Date.ToString();
                        EventStartTime.Text = lstEventSchedules[0].StartDateTime.ToString("hh:mm tt");
                        EventCodeTextBox.Text = lstEventSchedules[0].Code;
                        PropertyTextBox.Text = lstEventSchedules[0].Property;
                        var Enddate = lstEventSchedules[0].EndDateTime;
                        EventEnd.Text = Enddate.Date.ToString();
                        EventEndTime.Text = lstEventSchedules[0].EndDateTime.ToString("hh:mm tt");
                        int lastKey = 1;
                        List<EventSheduleBlock> lstEventScheduleBlock = new List<EventSheduleBlock>();
                        lstEventScheduleBlock = lstEventSchedules[0].Transactions;
                        if (lstEventScheduleBlock.Count > 0)
                            PatronxamGrid.ItemsSource = lstEventScheduleBlock;
                        if (lstGuestList.Count > 0)
                        {
                            stkpnlUniversalId.Children.Clear();
                            foreach (var guest in lstGuestList)
                            {
                                var userContAdd = new uctlEventScheduleBlockUniversalId();
                                tempList = PatrontoEventList;
                                tempList[lastKey] = "ucPlauctlEventScheduleBlockUniversalIdyerAddress" + lastKey;
                                PatrontoEventList = tempList;
                                userContAdd.Name = PatrontoEventList[lastKey];
                                userContAdd.BindGuest(guest);
                                userContAdd.ResetControl(false);
                                stkpnlUniversalId.Children.Add(userContAdd);
                                lastKey++;


                                var info = new PlayerInfo();
                                info.UniversalPlayerId = guest.UniversalPlayerID.Trim();
                                var searchPlayer = clientManager.searchPlayer(info);
                                ClientManager.EventGuestPlayerIDs = ClientManager.EventGuestPlayerIDs + "," + searchPlayer[0].PlayerId;
                            }
                        }
                        else
                        {
                            stkpnlUniversalId.Children.Clear();
                            UniversalIDTextBlock.Visibility = Visibility.Hidden;
                            PlayerNameTextBlock.Visibility = Visibility.Hidden;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent BindEventData -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the Guestbutton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Guestbutton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                lblMessage.Content = "";
                var PatronxamGridData = PatronxamGrid.ItemsSource as List<EventSheduleBlock>;
                if (PatronxamGridData == null && PatronxamGridData.Count == 0)
                {
                    lblMessage.Content = Client.Resources.Resource.NO_DATA_FOUND;
                    return;
                }
                int newGuestTotal = stkpnlUniversalId.Children.Count + 1;
                int quantity = 0;
                int? maxAllowed = 0;
                int allowedGuests = 0;
                foreach (var row in PatronxamGridData)
                {
                    quantity = row.AllocationCount;
                    if(quantity > 0)
                    {
                        maxAllowed = row.MaxAllowedPerPlayer;
                        allowedGuests = quantity - 1;
                        if (allowedGuests < 0)
                            allowedGuests = 0;
                        if (newGuestTotal > allowedGuests)
                        {
                            lblMessage.Content = Client.Resources.Resource.GUEST_NOT_ALLOWED;
                            return;
                        }
                    }
                }
                var ucUniversal = new uctlEventScheduleBlockUniversalId();
                stkpnlUniversalId.Children.Add(ucUniversal);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent Guestbutton_OnClick -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the Savebutton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Savebutton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                lblMessage.Content = "";
                bool OverrideEntry = false;
                bool rsvpValidation = true;

                var PatronxamGridData = PatronxamGrid.ItemsSource as List<EventSheduleBlock>;
                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == UPDATE_TICKET_STATUS_PERMISSION) == null && ClientManager.BlockAllocationID > 0)
                {
                    lblMessage.Content = TICKETS_PICKUP_ACCESS_DENIED;
                }
                else if (PatronxamGridData != null && PatronxamGridData.Count > 0)
                {
                    int Count = 0;
                    string allocationStatus = string.Empty;
                    foreach (var item in PatronxamGridData)
                    {
                        if(item.AllocationCount > 0)
                        {
                            statusVal = item.AllocationStatusID;
                            item.Status = item.AllocationStatus
                                .FirstOrDefault(x => x.AllocationStatusID == item.AllocationStatusID)
                                ?.AllocationStatus;
                            allocationStatus = item.Status;
                            AllocationCountVal = item.AllocationCount;
                            MaxAllowed = Convert.ToInt32(item.MaxAllowedPerPlayer);
                            if (RSVP_STATUS.Equals(allocationStatus, StringComparison.InvariantCultureIgnoreCase) && UIHelper.ValidatePlayerRestriction(Restrictions.RsvpEventBlockManagementReservations, this.Parent))
                            {
                                return;
                            }
                            if (statusVal > 0 && AllocationCountVal > 0)
                                Count = Count + 1;
                            if (AllocationCountVal > MaxAllowed)
                            {
                                OverrideEntry = true;
                            }

                            int totalNoOfMembers = AllocationCountVal;
                            if (MaxAllowed < totalNoOfMembers && !OverrideEntry)
                            {
                                lblMessage.Content = Client.Resources.Resource.MAX_ALLOWED_LIMIT + MaxAllowed;
                                return;
                            }
                        }
                    }
                    if (Count == 0)
                    {
                        lblMessage.Content = Client.Resources.Resource.MIN_BLOCK_EVENT; //"Please fill atleast one Block Event Values.";
                    }
                    foreach (var item in PatronxamGridData)
                    {
                        if (item.AllocationCount > 0)
                        {
                            EventBlockCount objList = clientmanger.GetEventBlockCount(item.EventScheduleBlockID);
                            if (ClientManager.EventDetailMove != "event")
                            {
                                if (objList.EventBlockLimit < (item.AllocationCount + objList.BlockAllocated))
                                {
                                    lblMessage.Content = Client.Resources.Resource.SEAT_NOT_AVAILABLE;
                                    rsvpValidation = false;
                                    return;
                                }

                            }
                            else
                            {
                                List<EventSchedule> lstEventSchedules = clientmanger.GetEventScheduleByEvent(ClientManager.AccountDetails.PlayerId, item.EventID, ClientManager.BlockAllocationID);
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
                                            lblMessage.Content = Client.Resources.Resource.SEAT_NOT_AVAILABLE;
                                            rsvpValidation = false;
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        if (objList.EventBlockLimit < (item.AllocationCount + objList.BlockAllocated))
                                        {
                                            lblMessage.Content = Client.Resources.Resource.SEAT_NOT_AVAILABLE;
                                            rsvpValidation = false;
                                            return;
                                        }
                                    }
                                }

                            }

                        }
                    }
                    if (OverrideEntry)
                    {
                        if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EVENTBLOCKOVERAGE") != null)
                        {
                            ConfirmBox.Visibility = Visibility.Visible;
                            ConfirmBox.UpdateMessageTextBlock.Text = "The ticket amount exceeds the Max # Allowed. Would you like to override?";
                        }
                        else
                            lblMessage.Content = Client.Resources.Resource.TICKET_AMOUNT_EXCEEDED;
                        return;
                    }
                    if (rsvpValidation)
                    {
                        ClientManager.OverrideType = ClientManager.OverRideType.EBMUpdateStatus;
                        this.AuthorizationBox.Visibility = Visibility.Visible;
                    }
                }
                else
                {
                    lblMessage.Content = Client.Resources.Resource.EVENT_BLOCK_REQUIRED;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent Savebutton_OnClick -->" + ex.Message);
            }
        }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        private bool Save(out decimal totalAmountToCharged)
        {
            bool result = false;
            totalAmountToCharged = 0;
            try
            {
                var PatronxamGridData = PatronxamGrid.ItemsSource as List<EventSheduleBlock>;
                if (PatronxamGridData != null && PatronxamGridData.Count > 0)
                {
                    foreach (var item in PatronxamGridData)
                    {
                        if (item.AllocationCount > 0)
                        {
                            statusVal = item.AllocationStatusID;
                            AllocationCountVal = item.AllocationCount;
                            Scheduleid = item.EventScheduleBlockID;
                            long blockAllocationID = 0;

                            if (statusVal > 0 && AllocationCountVal > 0 && Scheduleid > 0 && ClientManager.BlockAllocationID > 0)
                            {
                                totalAmountToCharged = clientManager.UpdateBlockAllocation(ClientManager.BlockAllocationID, statusVal, AllocationCountVal, ClientManager.LogedInUser);

                                if (ClientManager.BlockAllocationID > 0)
                                {
                                    string playerid = ClientManager.EventGuestPlayerIDs;
                                    long del = clientManager.DeleteBlockAllocationGuest(ClientManager.BlockAllocationID);
                                    if (del > 0)
                                    {
                                        if (playerid.Length > 0)
                                        {
                                            if (playerid.Length > 0 && playerid.Substring(0, 1) == ",")
                                                playerid = playerid.Substring(1, playerid.Length - 1);
                                            List<string> uniques = playerid.Split(',').Distinct().ToList();
                                            for (int i = 0; i < uniques.Count; i++)
                                            {
                                                uniques[i] = uniques[i].Trim();
                                                long id = clientManager.InsertBlockAllocationGuest(Convert.ToInt64(uniques[i]), ClientManager.BlockAllocationID, ClientManager.LogedInUser);
                                            }
                                        }
                                        result = true;
                                    }
                                    result = true;
                                }
                            }
                            else if (statusVal > 0 && AllocationCountVal > 0 && Scheduleid > 0 && ClientManager.BlockAllocationID == 0)
                            {
                                blockAllocationID = clientManager.InsertBlockAllocation(ClientManager.AccountDetails.PlayerId, Scheduleid, statusVal, AllocationCountVal, ClientManager.LogedInUser, ClientManager.PropertyID);
                                if (blockAllocationID > 0)
                                {
                                    string playerid = ClientManager.EventGuestPlayerIDs;
                                    if (playerid.Length > 0)
                                    {
                                        if (playerid.Length > 0 && playerid.Substring(0, 1) == ",")
                                            playerid = playerid.Substring(1, playerid.Length - 1);
                                        List<string> uniques = playerid.Split(',').Distinct().ToList();
                                        for (int i = 0; i < uniques.Count; i++)
                                        {
                                            uniques[i] = uniques[i].Trim();
                                            long id = clientManager.InsertBlockAllocationGuest(Convert.ToInt64(uniques[i]), blockAllocationID, ClientManager.LogedInUser);
                                        }
                                    }
                                    result = true;
                                }
                            }
                            string[] statusWithOffer = { "Picked Up", "Accepted", "RSVP" };
                            List<EventSheduleBlock> lstBlockDetails = clientmanger.GetEventBlockDetail(Scheduleid);
                            List<OfferInsertPlayer> lPlayerIds = new List<OfferInsertPlayer>();
                            PatronOffer patronOffer = CreatePatronOfferObj(lstBlockDetails, ClientManager.PropertyID);
                            OfferInsertPlayer offerInsertPlayer = new OfferInsertPlayer();
                            long.TryParse(ClientManager.objPlayerSearch.PlayerId, out long playerId);

                            if (!statusWithOffer.Contains(ClientManager.EventStatus) &&
                                (statusVal == 1 || statusVal == 2 || statusVal == 7))
                            {
                                if (patronOffer != null)
                                {
                                    offerInsertPlayer.PlayerId = playerId;
                                    lPlayerIds.Add(offerInsertPlayer);
                                    patronOffer.PlayerIds = ConversionHelper.ToDataTable(lPlayerIds);
                                    DataSet dsResult = clientManager.AssignSameOffertoMultiplePatron(patronOffer);
                                    if (dsResult != null && dsResult.Tables != null && dsResult.Tables[0].Rows.Count > 0)
                                    {
                                        ClientManager.LogPlayerOfferInsertErrors(dsResult);
                                    }
                                }
                            }
                            else if (statusWithOffer.Contains(ClientManager.EventStatus) && (statusVal == 3 || statusVal == 4 || statusVal == 8))
                            {
                                OfferInsertPlayer offerRemovetlayer = new OfferInsertPlayer();
                                offerRemovetlayer.PlayerId = playerId;
                                lPlayerIds.Add(offerRemovetlayer);
                                DataTable dtPlayerIds = ConversionHelper.ToDataTable(lPlayerIds);
                                DataSet dsResult = clientManager.RemoveOfferFromMultiPlePlayers(lstBlockDetails[0].OfferId, dtPlayerIds, patronOffer.UserId, ClientManager.PropertyID, patronOffer.AuthorizerId, "EventBlock", "::1", AuthorizationBox.CommentTextBox.Text, StaticGlobalInfo.longornull(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue), (long)ClientManager.OverRideType.DeleteOffer);

                                if (dsResult != null && dsResult.Tables != null && dsResult.Tables[0].Rows.Count > 0)
                                {
                                    ClientManager.LogPlayerOfferRemovalErrors(dsResult, lstBlockDetails[0].OfferId);
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent Save -->" + ex.Message);
            }
            return result;
        }

        private PatronOffer CreatePatronOfferObj(List<EventSheduleBlock> lstBlockDetails, long defaultPropertyID)
        {
            PatronOffer patronOffer = null;
            Offer offerDetail = clientManager.GetOfferDetails(lstBlockDetails[0].OfferId, 0);
            
            if (offerDetail != null)
            {
                if (SafeDataUtil.SafeBool(offerDetail.PrivateOffer.ToString()) &&
                                    (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == VIEWASSIGNPLAYERPRIVATEOFFERPERMISSION) != null))
                   return null;

                patronOffer = new PatronOffer();
                patronOffer.OfferName = offerDetail.OfferName;
                patronOffer.OfferType = offerDetail.OfferType;
                patronOffer.ExpirationDate = offerDetail.ExpirationDate;
                patronOffer.Amount = offerDetail.Amount;
                patronOffer.OfferMasterId = lstBlockDetails[0].OfferId;
                patronOffer.TransactionDate = DateTime.Now;
                patronOffer.Quantity = offerDetail.Quantity;
                patronOffer.Status = 1;
                patronOffer.UserId = offerDetail.UserID;
                patronOffer.AuthorizerId = offerDetail.UserID;
                patronOffer.SourcePropertyId = defaultPropertyID;
                patronOffer.GamingDate = DateTime.Now;
                patronOffer.AssignmentSource = "EventBlock";
                patronOffer.IPAddress = "::1";                                          //need to correct
                patronOffer.OverrideTypeId = (long)ClientManager.OverRideType.AssignOffer;
                patronOffer.Comments = AuthorizationBox.CommentTextBox.Text;
                patronOffer.PasswordUsed = true;
                patronOffer.ReasonId = Convert.ToInt64(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue); 
            }
            return patronOffer;
        }

        /// <summary>
        /// Confirms the box user confirmed.
        /// </summary>
        private void ConfirmBox_UserConfirmed()
        {
            try
            {
                ConfirmBox.Visibility = Visibility.Hidden;
                ClientManager.OverrideType = ClientManager.OverRideType.EBMUpdateStatus;
                AuthorizationBox.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the ConfirmBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (ConfirmBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the AuthorizationBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            try
            {
                if (AuthorizationBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = true;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Authorizations the box authorization confirmed.
        /// </summary>
        private void AuthorizationBox_AuthorizationConfirmed()
        {
            try
            {
                bool rsvpValidation = true;
                string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                string[] split = cookie.Split(new Char[] { ';' });
                var PatronxamGridData = PatronxamGrid.ItemsSource as List<EventSheduleBlock>;
                if (PatronxamGridData != null && PatronxamGridData.Count > 0)
                {
                    foreach (var item in PatronxamGridData)
                    {
                        if(item.AllocationCount > 0)
                        {
                            EventBlockCount objList = clientmanger.GetEventBlockCount(item.EventScheduleBlockID);
                            if (ClientManager.EventDetailMove != "event")
                            {
                                if (objList.EventBlockLimit < (item.AllocationCount + objList.BlockAllocated))
                                {
                                    lblMessage.Content = Client.Resources.Resource.SEAT_NOT_AVAILABLE;
                                    rsvpValidation = false;
                                    return;
                                }

                            }
                            else
                            {
                                List<EventSchedule> lstEventSchedules = clientmanger.GetEventScheduleByEvent(ClientManager.AccountDetails.PlayerId, item.EventID, ClientManager.BlockAllocationID);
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
                                            lblMessage.Content = Client.Resources.Resource.SEAT_NOT_AVAILABLE;
                                            rsvpValidation = false;
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        if (objList.EventBlockLimit < (item.AllocationCount + objList.BlockAllocated))
                                        {
                                            lblMessage.Content = Client.Resources.Resource.SEAT_NOT_AVAILABLE;
                                            rsvpValidation = false;
                                            return;
                                        }
                                    }
                                }

                            }
                        }
                    }
                }

                if (rsvpValidation)
                {
                    EventSheduleBlock eventSheduleBlock = (EventSheduleBlock)this.PatronxamGrid.ActiveItem;
                    ClientManager.Message = string.Empty;
                    bool result = Save(out decimal totalAmountToCharged);
                    if (result && totalAmountToCharged > 0)
                    {
                        ClientManager.Message = string.Empty;
                        decimal amountTobeDeducted = 0;
                        long parentTransId = 0;

                        if (statusVal.Equals(2)) // Adjustment in picked up status
                        {
                            amountTobeDeducted = totalAmountToCharged;
                        }
                        else if (statusVal != 2) // Reversal when status is Any Allocation Status
                        {
                            amountTobeDeducted = totalAmountToCharged;
                            if (Math.Sign(amountTobeDeducted).Equals(1))
                                parentTransId = eventSheduleBlock.TransactionId;
                            //     Convert.ToInt64(hdnTranId.Value);
                        }

                        //API call for transaction
                        long transactionId = GetAdjustmentDoneAfterDBSuccess(amountTobeDeducted, out string errorMsg, parentTransId);

                        if (!string.IsNullOrEmpty(errorMsg))
                        {
                            clientManager.UpdateBlockAllocation(ClientManager.BlockAllocationID, GetStatusValue(ClientManager.EventStatus), AllocationCountVal, ClientManager.LogedInUser);

                            ClientManager.Message = errorMsg;
                            ConfirmBoxRemove.Visibility = Visibility.Visible;

                            return;
                        }

                        //If API call get success save transaction id
                        if (transactionId > 0)
                        {
                            clientManager.UpdateBlockAllocation(ClientManager.BlockAllocationID, statusVal, AllocationCountVal, ClientManager.LogedInUser, transactionId);
                            ConfirmBoxRemove.Visibility = Visibility.Visible;
                        }
                        //If get fail for Redeem or reversal
                        else
                        {
                            ClientManager.Message = errorMsg;

                            //If transaction get failed status should be revert
                            clientManager.UpdateBlockAllocation(ClientManager.BlockAllocationID, GetStatusValue(ClientManager.EventStatus), AllocationCountVal, ClientManager.LogedInUser);
                            ConfirmBoxRemove.Visibility = Visibility.Visible;
                            return;
                        }
                    }
                    if (result)
                    {
                        ConfirmBoxRemove.Visibility = Visibility.Visible;
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnIsVisibleChanged event of the ConfirmBoxRemove control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void ConfirmBoxRemove_OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (ConfirmBoxRemove.Visibility == Visibility.Hidden)
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.EventBlocks);
            }
            else
            {
                ConfirmBoxRemove.DialogTitleLabel.Text = "Information";
                ConfirmBoxRemove.MessageTextBlock.Text = string.IsNullOrEmpty(ClientManager.Message) ? "Transaction is saved successfully." : ClientManager.Message;
            }
        }

        /// <summary>
        /// Gets the name of the descendant from.
        /// </summary>
        /// <param name="parent">The parent.</param>
        /// <param name="name">The name.</param>
        /// <returns>FrameworkElement.</returns>
        public static FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            if (count < 1)
                return null;

            FrameworkElement fe;

            for (int i = 0; i < count; i++)
            {
                fe = VisualTreeHelper.GetChild(parent, i) as FrameworkElement;
                if (fe != null)
                {
                    if (fe.Name == name)
                        return fe;

                    fe = GetDescendantFromName(fe, name);
                    if (fe != null)
                        return fe;
                }
            }

            return null;
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                ClientManager.EventGuestPlayerIDs = String.Empty;
                BindEventData();
                BindPatronGrid();
                ResetControl();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent UctlAddPatrontoEvent_OnLoaded -->" + ex.Message);
            }
        }
        #region Numeric
        /// <summary>
        /// Numerics the only.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Windows.Input.TextCompositionEventArgs"/> instance containing the event data.</param>
        private void NumericOnly(System.Object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = IsTextNumeric(e.Text);
        }

        /// <summary>
        /// Determines whether [is text numeric] [the specified string].
        /// </summary>
        /// <param name="str">The string.</param>
        /// <returns><c>true</c> if [is text numeric] [the specified string]; otherwise, <c>false</c>.</returns>
        private static bool IsTextNumeric(string str)
        {
            System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("[^0-9]");
            return reg.IsMatch(str);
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

        private long GetAdjustmentDoneAfterDBSuccess(decimal adjustmentAmount, out string errorMsg, long parentTransactionId = 0)
        {
            long resultTransactionId = 0;
            errorMsg = string.Empty;
            long.TryParse(ClientManager.objPlayerSearch.PlayerId, out long playerId);
            try
            {
                if (ClientManager.EventBucketViewId == 0 ||
                    ClientManager.PropertyID == 0 ||
                    playerId == 0)
                {
                    errorMsg = "Invalid bucketviewid, propertyId or playerId.";
                    ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent GetAdjustmentDoneAfterDBSuccess -->" + errorMsg);
                }
                else
                {
                    if (parentTransactionId != 0)
                    {
                        var voidcomp =  new List<CompIssueReversal> {new CompIssueReversal()
                        {
                            Amount = (Math.Abs(adjustmentAmount) > 0) ? (int?)null : 0,
                            BucketViewId = ClientManager.EventBucketViewId,  //  Convert.ToInt32(Session["BucketViewIdForCharge"]),
                            DefaultPropertyId = ClientManager.PropertyID,
                            InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                            OverrideTypeId = (long)ClientManager.OverRideType.EventBlock,
                            ParentTransactionId = parentTransactionId,
                            PlayerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId),
                            UserId = ClientManager.LoggedInUserId,
                            ReasonId = null,
                            Comments = null,
                            TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.EventBlock
                        } };    
                        (bool isSuccess, string message, long transactionId) = ClientManager.VoidComp(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId),voidcomp);
                        if (isSuccess && string.IsNullOrEmpty(message) && !transactionId.Equals(0))
                        {
                            resultTransactionId = transactionId;
                        }
                        else
                        {
                            errorMsg = $"Player transaction failed for PlayerId:{playerId} , {message} ";
                            ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent GetAdjustmentDoneAfterDBSuccess -->" + errorMsg);
                        }
                    }
                    else
                    {
                        PointInfo bucketTransaction = new PointInfo()
                        {
                            BucketViewId = ClientManager.EventBucketViewId,
                            PlayerId = playerId,
                            PropertyId = ClientManager.PropertyID,
                            TransactionDTO = DateTime.Now,
                            Amount = adjustmentAmount,
                            GamingDate = DateTime.MinValue,
                            InterfaceName = InterfacesEnum.LoyaltyLite.Description(),
                            TransactionTypeId = TransactionTypesEnum.Redeem,
                            TransactionInitiatorId = TransactionInitiatorsEnum.EventBlock,
                            UserId = ClientManager.LoggedInUserId
                        };

                        var transactionId = clientManager.PublishMessageForRedeemption(bucketTransaction, out string errorMessage);
                        if (string.IsNullOrWhiteSpace(errorMessage) && !transactionId.Equals(0))
                        {
                            resultTransactionId = transactionId;
                        }
                        else
                        {
                            ClientManager.logEvent(LogLevel.ERROR, $"Error in  uctlAddPatrontoEvent GetAdjustmentDoneAfterDBSuccess --> {playerId} " + errorMessage);
                            errorMsg = string.IsNullOrEmpty(errorMessage) ? "Bucket Limit exceeded for the transaction." : errorMessage;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPatrontoEvent GetAdjustmentDoneAfterDBSuccess -->" + ex.Message);
            }
            return resultTransactionId;
        }

        #endregion
    }
}

using Ati.Buckets.Models.BO.Point;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    /// <summary>
    /// View Model, bind with the Player Card Swipe to Pick Up Tickets.
    /// </summary>
    /// <seealso cref="ATI.Loyalty.Lite.Client.Utilities.ViewModelBase" />
    public class EventTicketPickUpVM : ViewModelBase
    {
        #region Private Variables
        private string _errorMessage = string.Empty;
        private string _cardSwipeHeader = string.Empty;
        private string _name = string.Empty;
        private string _universalPlayerId = string.Empty;
        private string _visibility;
        private string _buttonVisibility;
        private string _ticketPickUpWindowVisibility;
        private string _successVisibility;
        private string _authVisibility;
        private long _playerId = 0;
        private long statusVal = 0;
        private List<EventSheduleBlock> _events;
        private long _eventId;
        private long _eventBlock;
        private long _eventScheduleBlockId;
        private List<EventSheduleBlock> _eventBlocks;
        private DateTime _startDate = DateTime.MinValue;
        private DateTime _endDate = DateTime.MinValue;
        private RelayCommand _pickUpTickets;
        private RelayCommand _closeWindow;
        private RelayCommand _closeSuccessWindow;
        private RelayCommand _authorization;
        private RelayCommand _eventSelectionChanged;
        private RelayCommand _eventBlockSelectionChanged;
        private string _allocationCount = "1";

        private readonly IClientManager _clientManager;
        private readonly IPlayerBusiness _playerBusiness;
        private readonly Predicate<object> _canExecute;
        #endregion

        #region Constants
        private const string COMMA_DELIMITER = ", ";
        private const string EVENT_NOT_ASSOCIATED = "Player is not invited to any Event.";
        private const int ONE = 1;
        private const int ZERO = 0;
        private const string EVENT_MANAGEMENT = "Event Management";
        private const string COLLAPSED = "Collapsed";
        private const string VISIBLE = "Visible";
        private const string TICKETS_UNAVAILABLE_ERROR = " ticket(s) cannot be picked as Available Ticket(s) is/are ";
        private const string TICKET_PICKUP_ERROR = "Error occurred while picking up Tickets.";
        private const string TICKETS_PICKUP_ACCESS_DENIED = "Access Denied. You do not have appropriate permission.";
        private const string TICKETS_INVALID_ERROR = "Enter valid number of Tickets.";
        private const string EVENT_BLOCK_SELECTION_ERROR = "Error Occurred while selecting an Event Block.";
        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets the card swipe header.
        /// </summary>
        /// <value>
        /// The card swipe header.
        /// </value>
        public string CardSwipeHeader
        {
            get { return _cardSwipeHeader; }
            set
            {
                _cardSwipeHeader = value;
                this.NotifyPropertyChanged(nameof(CardSwipeHeader));
            }
        }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                _errorMessage = value;
                this.NotifyPropertyChanged(nameof(ErrorMessage));
            }
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                this.NotifyPropertyChanged(nameof(Name));
            }
        }

        /// <summary>
        /// Gets or sets the universal player identifier.
        /// </summary>
        /// <value>
        /// The universal player identifier.
        /// </value>
        public string UniversalPlayerId
        {
            get { return _universalPlayerId; }
            set
            {
                _universalPlayerId = value;
                this.NotifyPropertyChanged(nameof(UniversalPlayerId));
            }
        }

        /// <summary>
        /// Gets or sets the window visibility.
        /// </summary>
        /// <value>
        /// The window visibility.
        /// </value>
        public string WindowVisibility
        {
            get { return _visibility; }
            set
            {
                _visibility = value;
                this.NotifyPropertyChanged(nameof(WindowVisibility));
            }
        }
        public string ButtonVisibilty
        {
            get { return _buttonVisibility; }
            set
            {
                _buttonVisibility = value;
                this.NotifyPropertyChanged(nameof(ButtonVisibilty));
            }
        }

        public string TicketPickUpWindowVisibility
        {
            get { return _ticketPickUpWindowVisibility; }
            set
            {
                _ticketPickUpWindowVisibility = value;
                this.NotifyPropertyChanged(nameof(TicketPickUpWindowVisibility));
            }
        }

        /// <summary>
        /// Gets or sets the success window visibility.
        /// </summary>
        /// <value>
        /// The success window visibility.
        /// </value>
        public string SuccessWindowVisibility
        {
            get { return _successVisibility; }
            set
            {
                _successVisibility = value;
                this.NotifyPropertyChanged(nameof(SuccessWindowVisibility));
            }
        }

        /// <summary>
        /// Gets or sets the authorization visibility.
        /// </summary>
        /// <value>
        /// The authorization visibility.
        /// </value>
        public string AuthorizationVisibility
        {
            get { return _authVisibility; }
            set
            {
                _authVisibility = value;
                this.NotifyPropertyChanged(nameof(AuthorizationVisibility));
            }
        }

        /// <summary>
        /// Gets or sets the allocation count.
        /// </summary>
        /// <value>
        /// The allocation count.
        /// </value>
        public string AllocationCount
        {
            get { return _allocationCount; }
            set
            {
                _allocationCount = value;
                this.NotifyPropertyChanged(nameof(AllocationCount));
            }
        }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate
        {
            get { return _startDate; }
            set
            {
                _startDate = value;
                this.NotifyPropertyChanged(nameof(StartDate));
            }
        }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate
        {
            get { return _endDate; }
            set
            {
                _endDate = value;
                this.NotifyPropertyChanged(nameof(EndDate));
            }
        }

        /// <summary>
        /// Gets or sets the events.
        /// </summary>
        /// <value>
        /// The events.
        /// </value>
        public List<EventSheduleBlock> Events
        {
            get { return _events; }
            set
            {
                _events = value;
                this.NotifyPropertyChanged(nameof(Events));
            }
        }

        public long SelectedEvent
        {
            get { return _eventId; }
            set
            {
                _eventId = value;
                this.NotifyPropertyChanged(nameof(SelectedEvent));
            }
        }

        public long SelectedBlock
        {
            get { return _eventBlock; }
            set
            {
                _eventBlock = value;
                this.NotifyPropertyChanged(nameof(SelectedBlock));
            }
        }
        /// <summary>
        /// Gets or sets the event blocks.
        /// </summary>
        /// <value>
        /// The event blocks.
        /// </value>
        public List<EventSheduleBlock> EventBlocks
        {
            get { return _eventBlocks; }
            set
            {
                _eventBlocks = value;
                this.NotifyPropertyChanged(nameof(EventBlocks));
            }
        }
        #endregion

        #region RelayCommands
        public RelayCommand PickUpTickets
        {
            get
            {
                if (_pickUpTickets == null)
                {
                    _pickUpTickets = new RelayCommand(PickUpEventTickets, CanPickTickets);
                }

                return _pickUpTickets;
            }
            set
            {
                if (_pickUpTickets == value)
                {
                    return;
                }
                _pickUpTickets = value;
            }
        }

        public RelayCommand CloseWindowCommand
        {
            get
            {
                if (_closeWindow == null)
                {
                    _closeWindow = new RelayCommand(CloseWindow, _canExecute);
                }

                return _closeWindow;
            }
            set
            {
                if (_closeWindow == value)
                {
                    return;
                }
                _closeWindow = value;
            }
        }

        public RelayCommand EventSelectionChanged
        {
            get
            {
                if (_eventSelectionChanged == null)
                {
                    _eventSelectionChanged = new RelayCommand(Events_SelectionChanged, _canExecute);
                }

                return _eventSelectionChanged;
            }
            set
            {
                if (_eventSelectionChanged == value)
                {
                    return;
                }
                _eventSelectionChanged = value;
            }
        }

        public RelayCommand EventBlockSelectionChanged
        {
            get
            {
                if (_eventBlockSelectionChanged == null)
                {
                    _eventBlockSelectionChanged = new RelayCommand(EventBlock_SelectionChanged, _canExecute);
                }

                return _eventBlockSelectionChanged;
            }
            set
            {
                if (_eventBlockSelectionChanged == value)
                {
                    return;
                }
                _eventBlockSelectionChanged = value;
            }
        }

        public RelayCommand CloseSuccessWindowCommand
        {
            get
            {
                if (_closeSuccessWindow == null)
                {
                    _closeSuccessWindow = new RelayCommand(CloseSuccessWindow, _canExecute);
                }

                return _closeSuccessWindow;
            }
            set
            {
                if (_closeSuccessWindow == value)
                {
                    return;
                }
                _closeSuccessWindow = value;
            }
        }

        public RelayCommand Authorization
        {
            get
            {
                if (_authorization == null)
                {
                    _authorization = new RelayCommand(AuthorizationSuccess, _canExecute);
                }

                return _authorization;
            }
            set
            {
                if (_authorization == value)
                {
                    return;
                }
                _authorization = value;
            }
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="EventTicketPickUpVM"/> class.
        /// </summary>
        public EventTicketPickUpVM()
        {
            _clientManager = new ClientManager();
            _playerBusiness = new PlayerBusiness(new ClientManagerWrapper());
            _canExecute = new Predicate<object>((param) => { return true; });

            CardSwipeHeader = ATI.Loyalty.Lite.Client.Resources.Resource.EVENT_MANAGEMENT;
            ErrorMessage = string.Empty;
            WindowVisibility = VISIBLE;
            TicketPickUpWindowVisibility = VISIBLE;
            SuccessWindowVisibility = COLLAPSED;
            AuthorizationVisibility = COLLAPSED;

            UpdateUI();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EventTicketPickUpVM"/> class.
        /// </summary>
        /// <param name="clientManager">The client manager.</param>
        /// <param name="playerBusiness">The player business.</param>
        public EventTicketPickUpVM(IClientManager clientManager, IPlayerBusiness playerBusiness)
        {
            _clientManager = clientManager;
            _playerBusiness = playerBusiness;
            _canExecute = new Predicate<object>((param) => { return true; });
        }
        #endregion

        #region Method Declaration
        /// <summary>
        /// Picks up tickets.
        /// </summary>
        private void PickUpEventTickets(object param)
        {
            try
            {
                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EVENTBLOCKEDIT_PATRONTICKETSTATUS") != null)
                {
                    PlayerSearch player = GetPlayerDetails(App.UniversalPlayerId);
                    long _playerId = Convert.ToInt64(player.PlayerId);
                    ClientManager manager = new ClientManager();
                    EventSheduleBlock eventBlockDetail = GetEventBlockDetail(_eventScheduleBlockId);
                    PlayerRestriction playerRestriction = manager.GetPlayerRestriction(ClientManager.PropertyID, App.UniversalPlayerId, Restrictions.RsvpEventBlockManagementReservations, ClientManager.HasDapOverridePermissionGranted);

                    if (player.IsPlayerMerged || ClientManager.CheckDeceasedFlag(_playerId) || ClientManager.IsTempPlayer(_playerId) || ClientManager.IsArchivedPlayer(_playerId))
                    {
                        ErrorMessage = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                    }
                    else if (playerRestriction.IsRestricted)
                    {
                        ErrorMessage = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction?.ExclusionPlan?.ExclusionPlanName);
                    }
                    else if (eventBlockDetail == null)
                    {
                        ErrorMessage = "Player is not invited to any Event.";
                    }
                    else if (eventBlockDetail != null && eventBlockDetail.Available >= Convert.ToInt64(AllocationCount) && eventBlockDetail.MaxAllowedPerPlayer >= Convert.ToInt64(AllocationCount))
                    {
                        PickUpPlayerEventTickets();
                    }
                    else if (eventBlockDetail != null && eventBlockDetail.Available < Convert.ToInt64(AllocationCount))
                    {
                        ErrorMessage = AllocationCount + TICKETS_UNAVAILABLE_ERROR + eventBlockDetail.Available;
                    }
                    else if (eventBlockDetail != null && eventBlockDetail.MaxAllowedPerPlayer < Convert.ToInt64(AllocationCount))
                    {
                        if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EVENTBLOCKOVERAGE") != null)
                        {
                            ClientManager.OverrideType = ClientManager.OverRideType.EventBlock;
                            AuthorizationVisibility = VISIBLE;
                        }
                        else
                        {
                            ErrorMessage = AllocationCount + TICKETS_UNAVAILABLE_ERROR + eventBlockDetail.MaxAllowedPerPlayer;
                        }

                    }
                }
                else
                {
                    ErrorMessage = TICKETS_PICKUP_ACCESS_DENIED;
                }
            }
            catch (Exception ex)
            {
                _clientManager.LogInformation(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.Message);
                ErrorMessage = TICKET_PICKUP_ERROR;
            }
        }

        /// <summary>
        /// Closes the window.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void CloseWindow(object param)
        {
            try
            {
                UIHelper.RemoveComponent(App.InnerGrid);
            }
            catch (Exception ex)
            {
                _clientManager.LogInformation(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.Message);
            }
        }

        /// <summary>
        /// Eventses the selection changed.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void Events_SelectionChanged(object param)
        {
            try
            {
                SelectedBlock = ZERO;
                UpdateUI();
            }
            catch (Exception ex)
            {
                _clientManager.LogInformation(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.Message);
            }
        }

        /// <summary>
        /// Events the block selection changed.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void EventBlock_SelectionChanged(object param)
        {
            try
            {
                EventSheduleBlock block = EventBlocks.FirstOrDefault(x => x.BlockAllocationID == SelectedBlock);
                ErrorMessage = block != null ? string.Empty : EVENT_NOT_ASSOCIATED;
                StartDate = block != null ? block.ReservationStartDateTime.Value : DateTime.MinValue;
                EndDate = block != null ? block.ReservationEndDateTime.Value : DateTime.MinValue;
                AllocationCount = block != null ? block.AllocationCount.ToString() : ONE.ToString();
                _eventScheduleBlockId = block != null ? block.EventScheduleBlockID : ZERO;
            }
            catch (Exception ex)
            {
                _clientManager.LogInformation(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.Message);
                ErrorMessage = EVENT_BLOCK_SELECTION_ERROR;
            }
        }

        /// <summary>
        /// Determines whether this instance [can pick tickets] the specified parameter.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns>
        ///   <c>true</c> if this instance [can pick tickets] the specified parameter; otherwise, <c>false</c>.
        /// </returns>
        private bool CanPickTickets(object param)
        {
            Regex regex = new Regex("^([1-9][0-9]*)$");
            bool validTicketCount = regex.IsMatch(AllocationCount.ToString());

            if (!validTicketCount) ErrorMessage = TICKETS_INVALID_ERROR;
            else if (ErrorMessage == TICKETS_INVALID_ERROR) ErrorMessage = string.Empty;

            return validTicketCount;
        }

        /// <summary>
        /// Updates the UI.
        /// </summary>
        private void UpdateUI()
        {
            try
            {
                //Get Player Details.
                PlayerSearch player = GetPlayerDetails(App.UniversalPlayerId);
                Name = player.FirstName + COMMA_DELIMITER + player.LastName;
                UniversalPlayerId = player.UniversalPlayerId;
                _playerId = Convert.ToInt64(player.PlayerId);
                //Store in Session
                ClientManager.objPlayerSearch.PlayerId = _playerId.ToString();
                ButtonVisibilty = VISIBLE;
                //GetEvents
                List<EventSheduleBlock> eventBlocks = GetEventBlockDetails(_playerId);

                if (SelectedEvent == ZERO)
                {
                    Events = eventBlocks != null && eventBlocks.Count > ZERO ? eventBlocks.GroupBy(x => x.EventID).Select(g => g.First()).ToList() : new List<EventSheduleBlock>();
                    SelectedEvent = Events != null && Events.Count > ZERO ? Events.First().EventID : ZERO;
                }

                //Event Blocks
                List<EventSheduleBlock> filteredBlocks = eventBlocks
                    .Where(x => x.EventID == SelectedEvent)
                    .OrderBy(x => x.ReservationStartDateTime).ToList();

                if (SelectedBlock == ZERO)
                {
                    EventBlocks = filteredBlocks;
                    SelectedBlock = filteredBlocks != null && filteredBlocks.Count > ZERO ? filteredBlocks.First().BlockAllocationID : ZERO;
                }

                EventSheduleBlock block = filteredBlocks.FirstOrDefault(x => x.BlockAllocationID == SelectedBlock);
                ErrorMessage = block != null ? string.Empty : EVENT_NOT_ASSOCIATED;
                StartDate = block != null ? block.ReservationStartDateTime.Value : DateTime.MinValue;
                EndDate = block != null ? block.ReservationEndDateTime.Value : DateTime.MinValue;
                AllocationCount = block != null ? block.AllocationCount.ToString() : ONE.ToString();
                _eventScheduleBlockId = block != null ? block.EventScheduleBlockID : ZERO;
                ClientManager.EventBucketViewId = block != null ? block.BucketViewID : ZERO;
                statusVal = block != null ? Convert.ToInt32(block.Status) : 0;
                if (statusVal.Equals(0) || statusVal.Equals((long)AllocationStatus.PickedUp))
                {
                    ErrorMessage = EVENT_NOT_ASSOCIATED;
                    ButtonVisibilty = COLLAPSED;
                }
            }
            catch (Exception ex)
            {
                _clientManager.LogInformation(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.Message);
                ErrorMessage = TICKET_PICKUP_ERROR;
            }
        }

        /// <summary>
        /// Closes the success window.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void CloseSuccessWindow(object param)
        {
            UIHelper.RemoveComponent(App.InnerGrid);
        }

        /// <summary>
        /// Authorizations the success.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void AuthorizationSuccess(object param)
        {
            AuthorizationVisibility = COLLAPSED;
            PickUpPlayerEventTickets();
        }
        #endregion

        #region Service Calls
        /// <summary>
        /// Gets the event block details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        private List<EventSheduleBlock> GetEventBlockDetails(long playerId)
        {
            List<EventSheduleBlock> eventBlocks = new List<EventSheduleBlock>();
            try
            {
                eventBlocks = _clientManager.GetEventBlockDetails(playerId);
                foreach (var item in eventBlocks.Where(w => w.ReservationEndDateTime == DateTime.MinValue))
                {
                    item.ReservationEndDateTime = item.ScheduleEndDateTime;
                    item.ReservationStartDateTime = item.ScheduleStartDateTime;
                }

                eventBlocks = eventBlocks
                    .Where(y => (AllocationStatus)y.AllocationStatusID != AllocationStatus.PickedUp && y.ReservationEndDateTime > DateTime.Now)
                    .OrderBy(x => x.ReservationStartDateTime).ToList();

            }
            catch (Exception ex)
            {
                _clientManager.LogInformation(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.Message);
            }
            return eventBlocks;
        }

        /// <summary>
        /// Gets the event block detail.
        /// </summary>
        /// <param name="scheduleBlockId">The schedule block identifier.</param>
        /// <returns></returns>
        private EventSheduleBlock GetEventBlockDetail(long scheduleBlockId)
        {
            List<EventSheduleBlock> eventBlocks = new List<EventSheduleBlock>();
            try
            {
                eventBlocks = _clientManager.GetEventBlockDetail(scheduleBlockId);
            }
            catch (Exception ex)
            {
                _clientManager.LogInformation(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.Message);
            }
            return eventBlocks.FirstOrDefault();
        }

        /// <summary>
        /// Gets the player details.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        private PlayerSearch GetPlayerDetails(string universalPlayerId)
        {
            List<PlayerSearch> players = _playerBusiness.SearchPlayer(new PlayerInfo() { UniversalPlayerId = universalPlayerId });
            return players != null && players.Count > 0 ? players.First() : new PlayerSearch();
        }

        /// <summary>
        /// Picks up tickets.
        /// </summary>
        private void PickUpPlayerEventTickets()
        {
            try
            {
                decimal totalAmountToCharged = _clientManager.UpdateBlockAllocation(SelectedBlock, (long)AllocationStatus.PickedUp, Convert.ToInt16(AllocationCount), ClientManager.LogedInUser);
                if (totalAmountToCharged > 0)
                {
                    ServiceCallForPickUpTickets(totalAmountToCharged);
                    ErrorMessage = string.Empty;
                    WindowVisibility = COLLAPSED;
                    SuccessWindowVisibility = VISIBLE;
                }
                else
                {
                    ErrorMessage = TICKET_PICKUP_ERROR;
                    WindowVisibility = VISIBLE;
                }
            }
            catch (Exception ex)
            {
                _clientManager.LogInformation(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.Message);
                ErrorMessage = TICKET_PICKUP_ERROR;
                TicketPickUpWindowVisibility = VISIBLE;
                WindowVisibility = VISIBLE;
            }
        }

        private void ServiceCallForPickUpTickets(decimal amountTobeDeducted = 0)
        {
            if (amountTobeDeducted > 0)
            {
                //API call for transaction
                long transactionId = GetAdjustmentDoneAfterDBSuccess(amountTobeDeducted, out string errorMsg, 0);

                //If Session object is null
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    _clientManager.UpdateBlockAllocation(SelectedBlock, statusVal, Convert.ToInt16(AllocationCount), ClientManager.LogedInUser);
                }

                //If API call get success save transaction id
                if (transactionId > 0)
                {
                    _clientManager.UpdateBlockAllocation(SelectedBlock, (long)AllocationStatus.PickedUp, Convert.ToInt16(AllocationCount), ClientManager.LogedInUser, transactionId);
                }
                //If get fail for Redeem
                else
                {
                    //If transaction get failed status should be revert
                    _clientManager.UpdateBlockAllocation(SelectedBlock, statusVal, Convert.ToInt16(AllocationCount), ClientManager.LogedInUser);
                }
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
                    ClientManager.logEvent(LogLevel.ERROR, "Error in  EventTicketPickupVM GetAdjustmentDoneAfterDBSuccess -->" + errorMsg);
                }
                else
                {
                    var redeemRequestMessage = GetTransactionRequestForRedeemption(
                        ClientManager.EventBucketViewId,
                        Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId),
                        ClientManager.PropertyID,
                        DateTime.Now,
                        adjustmentAmount,
                        DateTime.MinValue,
                        InterfacesEnum.OasisLoyaltyWeb.Description(),
                        TransactionTypesEnum.Redeem,
                        TransactionInitiatorsEnum.EventBlock,
                         ClientManager.LoggedInUserId);

                    ClientManager clientManager = new ClientManager();

                    var transactionId = clientManager.PublishMessageForRedeemption(redeemRequestMessage, out string errorMessage);

                    if (string.IsNullOrWhiteSpace(errorMessage) && !transactionId.Equals(0))
                    {
                        resultTransactionId = transactionId;
                    }
                    else
                    {
                        ClientManager.logEvent(LogLevel.ERROR, GetType().Name + "Player transaction failed for:" + errorMessage);
                        errorMsg = errorMessage;
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, GetType().Name + ex.Message);
            }
            return resultTransactionId;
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

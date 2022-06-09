using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Interfaces;
using System.Collections.Generic;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity;

namespace SideCar.Client.UnitTest.ViewModel
{
    [TestClass]
    public class EventTicketPickUpVMTest
    {
        #region Variable Declaration
        private EventTicketPickUpVM _ticketPickUpMv;
        private Mock<IClientManager> _clientManager;
        private Mock<IPlayerBusiness> _playerBusiness = null;
        private Predicate<object> _canExecute;
        private Action<object> _execute;
        #endregion

        #region Constants
        private const string EVENT_NOT_ASSOCIATED = "Player is not invited to any Event.";
        private const string TICKET_PICKUP_ERROR = "Error occurred while picking up Tickets.";
        private const string EVENT_BLOCK_SELECTION_ERROR = "Error Occurred while selecting an Event Block.";
        private const string COLLAPSED = "Collapsed";
        private const string VISIBLE = "Visible";
        private const string TICKETS_UNAVAILABLE_ERROR = " ticket(s) cannot be picked as Available Ticket(s) is/are ";
        private const string MAGIC_NUMBER_ONE = "1";
        private const string MAGIC_NUMBER_TWO = "2";
        private const string MAGIC_NUMBER_THREE = "3";
        private const string SC_EVENTBLOCKEDIT_PATRONTICKETSTATUS = "SC_EVENTBLOCKEDIT_PATRONTICKETSTATUS";
        private const string SC_EVENTBLOCKOVERAGE = "SC_EVENTBLOCKOVERAGE";
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _clientManager = new Mock<IClientManager>();
            _playerBusiness = new Mock<IPlayerBusiness>();
            _ticketPickUpMv = new EventTicketPickUpVM(_clientManager.Object, _playerBusiness.Object);
            _canExecute = new Predicate<object>((param) => { return true; });
            _execute = new Action<object>((param) => { });
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _clientManager = null;
            _playerBusiness = null;
            _ticketPickUpMv = null;
        }
        #endregion

        #region Test Methods
        /// <summary>
        /// Events the selection changed success.
        /// </summary>
        [TestMethod]
        public void EventSelectionChanged_Success()
        {
            //Set Up
            _clientManager.Setup(fake => fake.GetEventBlockDetails(It.IsAny<long>())).Returns(new List<EventSheduleBlock>() { new EventSheduleBlock() { AllocationStatusID = (long)AllocationStatus.PickedUp, ReservationEndDateTime = DateTime.Now, ReservationStartDateTime = DateTime.Now }, new EventSheduleBlock() { AllocationStatusID = (long)AllocationStatus.Invited, ScheduleEndDateTime = DateTime.Now.AddDays(1), ScheduleStartDateTime = DateTime.Now.AddDays(1), ReservationEndDateTime = DateTime.MinValue, ReservationStartDateTime = DateTime.MinValue } });
            _playerBusiness.Setup(fake => fake.SearchPlayer(It.IsAny<PlayerInfo>())).Returns(new List<PlayerSearch>() { new PlayerSearch() { PlayerId = MAGIC_NUMBER_ONE, FirstName = "Unit", LastName = "Test", UniversalPlayerId = "CA000000563" } });

            //Act
            if (_ticketPickUpMv.EventSelectionChanged.CanExecute(null))
                _ticketPickUpMv.EventSelectionChanged.Execute(null);

            //Assert
            Assert.IsNotNull(_ticketPickUpMv.EventBlocks);
            Assert.IsNotNull(_ticketPickUpMv.Events);
            Assert.AreEqual(1, _ticketPickUpMv.EventBlocks.Count);
            Assert.AreEqual(1, _ticketPickUpMv.Events.Count);
        }

        /// <summary>
        /// Events the selection changed error.
        /// </summary>
        [TestMethod]
        public void EventSelectionChanged_Error()
        {
            //Set Up
            _clientManager.Setup(fake => fake.GetEventBlockDetails(It.IsAny<long>())).Returns(new List<EventSheduleBlock>());
            _playerBusiness.Setup(fake => fake.SearchPlayer(It.IsAny<PlayerInfo>())).Returns(new List<PlayerSearch>() { new PlayerSearch() { PlayerId = MAGIC_NUMBER_ONE, FirstName = "Unit", LastName = "Test", UniversalPlayerId = "CA000000563" } });

            //Act
            if (_ticketPickUpMv.EventSelectionChanged.CanExecute(null))
                _ticketPickUpMv.EventSelectionChanged.Execute(null);

            //Assert
            Assert.AreEqual(EVENT_NOT_ASSOCIATED, _ticketPickUpMv.ErrorMessage);
        }

        /// <summary>
        /// Events the selection changed get event blocks throws exception.
        /// </summary>
        [TestMethod]
        public void EventSelectionChanged_GetEventBlocks_ThrowsException()
        {
            //Set Up
            _clientManager.Setup(fake => fake.GetEventBlockDetails(It.IsAny<long>())).Throws(new SystemException());
            _playerBusiness.Setup(fake => fake.SearchPlayer(It.IsAny<PlayerInfo>())).Returns(new List<PlayerSearch>() { new PlayerSearch() { PlayerId = MAGIC_NUMBER_ONE, FirstName = "Unit", LastName = "Test", UniversalPlayerId = "CA000000563" } });

            //Act
            if (_ticketPickUpMv.EventSelectionChanged.CanExecute(null))
                _ticketPickUpMv.EventSelectionChanged.Execute(null);

            //Assert
            Assert.AreEqual(EVENT_NOT_ASSOCIATED, _ticketPickUpMv.ErrorMessage);
        }

        /// <summary>
        /// Events the selection changed get player detail throws exception.
        /// </summary>
        [TestMethod]
        public void EventSelectionChanged_GetPlayerDetail_ThrowsException()
        {
            //Set Up
            _clientManager.Setup(fake => fake.GetEventBlockDetails(It.IsAny<long>())).Returns(new List<EventSheduleBlock>());
            _playerBusiness.Setup(fake => fake.SearchPlayer(It.IsAny<PlayerInfo>())).Throws(new SystemException());

            //Act
            if (_ticketPickUpMv.EventSelectionChanged.CanExecute(null))
                _ticketPickUpMv.EventSelectionChanged.Execute(null);

            //Assert
            Assert.AreEqual(TICKET_PICKUP_ERROR, _ticketPickUpMv.ErrorMessage);
        }

        /// <summary>
        /// Events the block selection changed success.
        /// </summary>
        [TestMethod]
        public void EventBlockSelectionChanged_Success()
        {
            //Set Up            
            _ticketPickUpMv.EventBlocks = new List<EventSheduleBlock>() { new EventSheduleBlock() { AllocationStatusID = (long)AllocationStatus.PickedUp, ReservationEndDateTime = DateTime.Now, ReservationStartDateTime = DateTime.Now }, new EventSheduleBlock() { AllocationStatusID = (long)AllocationStatus.Invited, ReservationEndDateTime = DateTime.Now.AddDays(1), ReservationStartDateTime = DateTime.Now.AddDays(1), AllocationCount = 1,BlockAllocationID = 1} };
            _ticketPickUpMv.SelectedBlock = 1;

            //Act
            if (_ticketPickUpMv.EventBlockSelectionChanged.CanExecute(null))
                _ticketPickUpMv.EventBlockSelectionChanged.Execute(null);

            //Assert
            Assert.AreEqual(MAGIC_NUMBER_ONE, _ticketPickUpMv.AllocationCount);
            Assert.AreEqual(string.Empty, _ticketPickUpMv.ErrorMessage);
        }

        /// <summary>
        /// Events the block selection changed error.
        /// </summary>
        [TestMethod]
        public void EventBlockSelectionChanged_Error()
        {
            //Set Up
            _ticketPickUpMv.EventBlocks = new List<EventSheduleBlock>() { new EventSheduleBlock() };
            _ticketPickUpMv.SelectedBlock = 1;

            //Act
            if (_ticketPickUpMv.EventBlockSelectionChanged.CanExecute(null))
                _ticketPickUpMv.EventBlockSelectionChanged.Execute(null);

            //Assert
            Assert.AreEqual(EVENT_NOT_ASSOCIATED, _ticketPickUpMv.ErrorMessage);
        }

        /// <summary>
        /// Events the block selection changed throws exception.
        /// </summary>
        [TestMethod]
        public void EventBlockSelectionChanged_ThrowsException()
        {
            //Set Up
            _ticketPickUpMv.SelectedBlock = 1;

            //Act
            if (_ticketPickUpMv.EventBlockSelectionChanged.CanExecute(null))
                _ticketPickUpMv.EventBlockSelectionChanged.Execute(null);

            //Assert
            Assert.AreEqual(EVENT_BLOCK_SELECTION_ERROR, _ticketPickUpMv.ErrorMessage);
        }

        /// <summary>
        /// Determines whether this instance [can pick ticket success].
        /// </summary>
        [TestMethod]
        public void CanPickTicket_Success()
        {
            //Set Up
            _ticketPickUpMv.AllocationCount = MAGIC_NUMBER_ONE;

            //Act
            bool canPickTickets = _ticketPickUpMv.PickUpTickets.CanExecute(null);

            //Assert
            Assert.AreEqual(true, canPickTickets);
        }

        /// <summary>
        /// Closes the window success.
        /// </summary>
        [TestMethod]
        public void CloseWindow_Success()
        {
            //Act
            bool closeWindow = _ticketPickUpMv.CloseSuccessWindowCommand.CanExecute(null);
            if (closeWindow)
            {
                _ticketPickUpMv.CloseSuccessWindowCommand.Execute(null);
            }

            //Assert
            Assert.AreEqual(true, closeWindow);
        }

        /// <summary>
        /// Picks up tickets relay command setter.
        /// </summary>
        [TestMethod]
        public void PickUpTickets_RelayCommand_Setter()
        {
            //Set Up
            _ticketPickUpMv.PickUpTickets = new ATI.Loyalty.Lite.Client.Utilities.RelayCommand(_execute, _canExecute);

            //Act
            bool canExecute = _ticketPickUpMv.PickUpTickets.CanExecute(null);

            //Assert
            Assert.AreEqual(true, canExecute);
        }

        /// <summary>
        /// Closes the window command relay command setter.
        /// </summary>
        [TestMethod]
        public void CloseWindowCommand_RelayCommand_Setter()
        {
            //Set Up
            _ticketPickUpMv.CloseWindowCommand = new ATI.Loyalty.Lite.Client.Utilities.RelayCommand(_execute, _canExecute);

            //Act
            bool canExecute = _ticketPickUpMv.CloseWindowCommand.CanExecute(null);

            //Assert
            Assert.AreEqual(true, canExecute);
        }

        /// <summary>
        /// Events the selection changed relay command setter.
        /// </summary>
        [TestMethod]
        public void EventSelectionChanged_RelayCommand_Setter()
        {
            //Set Up
            _ticketPickUpMv.EventSelectionChanged = new ATI.Loyalty.Lite.Client.Utilities.RelayCommand(_execute, _canExecute);

            //Act
            bool canExecute = _ticketPickUpMv.EventSelectionChanged.CanExecute(null);

            //Assert
            Assert.AreEqual(true, canExecute);
        }

        /// <summary>
        /// Events the block selection changed relay command setter.
        /// </summary>
        [TestMethod]
        public void EventBlockSelectionChanged_RelayCommand_Setter()
        {
            //Set Up
            _ticketPickUpMv.EventBlockSelectionChanged = new ATI.Loyalty.Lite.Client.Utilities.RelayCommand(_execute, _canExecute);

            //Act
            bool canExecute = _ticketPickUpMv.EventBlockSelectionChanged.CanExecute(null);

            //Assert
            Assert.AreEqual(true, canExecute);
        }

        /// <summary>
        /// Closes the success window command relay command setter.
        /// </summary>
        [TestMethod]
        public void CloseSuccessWindowCommand_RelayCommand_Setter()
        {
            //Set Up
            _ticketPickUpMv.CloseSuccessWindowCommand = new ATI.Loyalty.Lite.Client.Utilities.RelayCommand(_execute, _canExecute);

            //Act
            bool canExecute = _ticketPickUpMv.CloseSuccessWindowCommand.CanExecute(null);

            //Assert
            Assert.AreEqual(true, canExecute);
        }

        /// <summary>
        /// Authorizations the relay command setter.
        /// </summary>
        [TestMethod]
        public void Authorization_RelayCommand_Setter()
        {
            //Set Up
            _ticketPickUpMv.Authorization = new ATI.Loyalty.Lite.Client.Utilities.RelayCommand(_execute, _canExecute);

            //Act
            bool canExecute = _ticketPickUpMv.Authorization.CanExecute(null);

            //Assert
            Assert.AreEqual(true, canExecute);
        }

        /// <summary>
        /// Picks up event ticket allocation within limits success.
        /// </summary>
        [TestMethod]
        public void PickUpEventTicket_AllocationWithinLimits_Success()
        {
            //Set Up
            ClientManager.allowedPermissions = new List<ADGroupFunctions>() { new ADGroupFunctions() { ADGroupFunctionDesc = SC_EVENTBLOCKEDIT_PATRONTICKETSTATUS } };
            _clientManager.Setup(fake => fake.GetEventBlockDetail(It.IsAny<long>())).Returns(new List<EventSheduleBlock>() {new EventSheduleBlock() { Available = 1,MaxAllowedPerPlayer = 1, AllocationStatusID = (long)AllocationStatus.Invited, ScheduleEndDateTime = DateTime.Now.AddDays(1), ScheduleStartDateTime = DateTime.Now.AddDays(1), ReservationEndDateTime = DateTime.MinValue, ReservationStartDateTime = DateTime.MinValue } });
            _clientManager.Setup(fake => fake.UpdateBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(1);
            _playerBusiness.Setup(fake => fake.SearchPlayer(It.IsAny<PlayerInfo>())).Returns(new List<PlayerSearch>() { new PlayerSearch() { PlayerId = MAGIC_NUMBER_ONE, FirstName = "Unit", LastName = "Test", UniversalPlayerId = "CA000000563" } });
            _ticketPickUpMv.AllocationCount = MAGIC_NUMBER_ONE;

            //Act
            if (_ticketPickUpMv.PickUpTickets.CanExecute(null))
                _ticketPickUpMv.PickUpTickets.Execute(null);

            //Assert
            Assert.AreEqual(string.Empty, _ticketPickUpMv.ErrorMessage);
            Assert.AreEqual(COLLAPSED, _ticketPickUpMv.WindowVisibility);
            Assert.AreEqual(VISIBLE, _ticketPickUpMv.SuccessWindowVisibility);
        }

        [TestMethod]
        public void PickUpEventTicket_AllocationWithinLimits_Error()
        {
            //Set Up
            ClientManager.allowedPermissions = new List<ADGroupFunctions>() { new ADGroupFunctions() { ADGroupFunctionDesc = SC_EVENTBLOCKEDIT_PATRONTICKETSTATUS } };
            _clientManager.Setup(fake => fake.GetEventBlockDetail(It.IsAny<long>())).Returns(new List<EventSheduleBlock>() { new EventSheduleBlock() { Available = 1, MaxAllowedPerPlayer = 1, AllocationStatusID = (long)AllocationStatus.Invited, ScheduleEndDateTime = DateTime.Now.AddDays(1), ScheduleStartDateTime = DateTime.Now.AddDays(1), ReservationEndDateTime = DateTime.MinValue, ReservationStartDateTime = DateTime.MinValue } });
            _clientManager.Setup(fake => fake.UpdateBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long?>())).Throws(new SystemException());
            _playerBusiness.Setup(fake => fake.SearchPlayer(It.IsAny<PlayerInfo>())).Returns(new List<PlayerSearch>() { new PlayerSearch() { PlayerId = MAGIC_NUMBER_ONE, FirstName = "Unit", LastName = "Test", UniversalPlayerId = "CA000000563" } });
            _ticketPickUpMv.AllocationCount = MAGIC_NUMBER_ONE;

            //Act
            if (_ticketPickUpMv.PickUpTickets.CanExecute(null))
                _ticketPickUpMv.PickUpTickets.Execute(null);

            //Assert
            Assert.AreEqual(TICKET_PICKUP_ERROR, _ticketPickUpMv.ErrorMessage);
            Assert.AreEqual(VISIBLE, _ticketPickUpMv.WindowVisibility);
            Assert.AreEqual(VISIBLE, _ticketPickUpMv.TicketPickUpWindowVisibility);
        }

        /// <summary>
        /// Picks up event ticket allocation more than maximum allowed error.
        /// </summary>
        [TestMethod]
        public void PickUpEventTicket_AllocationMoreThanMaxAllowed_Error()
        {
            //Set Up
            ClientManager.allowedPermissions = new List<ADGroupFunctions>() { new ADGroupFunctions() { ADGroupFunctionDesc = SC_EVENTBLOCKEDIT_PATRONTICKETSTATUS } };
            _clientManager.Setup(fake => fake.GetEventBlockDetail(It.IsAny<long>())).Returns(new List<EventSheduleBlock>() { new EventSheduleBlock() { Available = 2, MaxAllowedPerPlayer = 1, AllocationStatusID = (long)AllocationStatus.Invited, ScheduleEndDateTime = DateTime.Now.AddDays(1), ScheduleStartDateTime = DateTime.Now.AddDays(1), ReservationEndDateTime = DateTime.MinValue, ReservationStartDateTime = DateTime.MinValue } });
            _clientManager.Setup(fake => fake.UpdateBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long>())).Returns(1);
            _playerBusiness.Setup(fake => fake.SearchPlayer(It.IsAny<PlayerInfo>())).Returns(new List<PlayerSearch>() { new PlayerSearch() { PlayerId = MAGIC_NUMBER_ONE, FirstName = "Unit", LastName = "Test", UniversalPlayerId = "CA000000563" } });
            _ticketPickUpMv.AllocationCount = MAGIC_NUMBER_TWO;

            //Act
            if (_ticketPickUpMv.PickUpTickets.CanExecute(null))
                _ticketPickUpMv.PickUpTickets.Execute(null);

            //Assert
            Assert.AreEqual(_ticketPickUpMv.AllocationCount + TICKETS_UNAVAILABLE_ERROR + MAGIC_NUMBER_ONE, _ticketPickUpMv.ErrorMessage);
        }

        /// <summary>
        /// Picks up event ticket allocation more than available error.
        /// </summary>
        [TestMethod]
        public void PickUpEventTicket_AllocationMoreThanAvailable_Error()
        {
            //Set Up
            ClientManager.allowedPermissions = new List<ADGroupFunctions>() { new ADGroupFunctions() { ADGroupFunctionDesc = SC_EVENTBLOCKEDIT_PATRONTICKETSTATUS } };
            _clientManager.Setup(fake => fake.GetEventBlockDetail(It.IsAny<long>())).Returns(new List<EventSheduleBlock>() { new EventSheduleBlock() { Available = 2, MaxAllowedPerPlayer = 1, AllocationStatusID = (long)AllocationStatus.Invited, ScheduleEndDateTime = DateTime.Now.AddDays(1), ScheduleStartDateTime = DateTime.Now.AddDays(1), ReservationEndDateTime = DateTime.MinValue, ReservationStartDateTime = DateTime.MinValue } });
            _clientManager.Setup(fake => fake.UpdateBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long>())).Returns(1);
            _playerBusiness.Setup(fake => fake.SearchPlayer(It.IsAny<PlayerInfo>())).Returns(new List<PlayerSearch>() { new PlayerSearch() { PlayerId = MAGIC_NUMBER_ONE, FirstName = "Unit", LastName = "Test", UniversalPlayerId = "CA000000563" } });
            _ticketPickUpMv.AllocationCount = MAGIC_NUMBER_THREE;

            //Act
            if (_ticketPickUpMv.PickUpTickets.CanExecute(null))
                _ticketPickUpMv.PickUpTickets.Execute(null);

            //Assert
            Assert.AreEqual(_ticketPickUpMv.AllocationCount + TICKETS_UNAVAILABLE_ERROR + MAGIC_NUMBER_TWO, _ticketPickUpMv.ErrorMessage);
        }

        /// <summary>
        /// Picks up event ticket allocation more than maximum allowed success.
        /// </summary>
        [TestMethod]
        public void PickUpEventTicket_AllocationMoreThanMaxAllowed_Success()
        {
            //Set Up
            ClientManager.allowedPermissions = new List<ADGroupFunctions>() { new ADGroupFunctions() { ADGroupFunctionDesc = SC_EVENTBLOCKEDIT_PATRONTICKETSTATUS }, new ADGroupFunctions() { ADGroupFunctionDesc = SC_EVENTBLOCKOVERAGE } };
            _clientManager.Setup(fake => fake.GetEventBlockDetail(It.IsAny<long>())).Returns(new List<EventSheduleBlock>() { new EventSheduleBlock() { Available = 2, MaxAllowedPerPlayer = 1, AllocationStatusID = (long)AllocationStatus.Invited, ScheduleEndDateTime = DateTime.Now.AddDays(1), ScheduleStartDateTime = DateTime.Now.AddDays(1), ReservationEndDateTime = DateTime.MinValue, ReservationStartDateTime = DateTime.MinValue } });
            _clientManager.Setup(fake => fake.UpdateBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long>())).Returns(1);
            _playerBusiness.Setup(fake => fake.SearchPlayer(It.IsAny<PlayerInfo>())).Returns(new List<PlayerSearch>() { new PlayerSearch() { PlayerId = MAGIC_NUMBER_ONE, FirstName = "Unit", LastName = "Test", UniversalPlayerId = "CA000000563" } });
            _ticketPickUpMv.AllocationCount = MAGIC_NUMBER_TWO;

            //Act
            if (_ticketPickUpMv.PickUpTickets.CanExecute(null))
                _ticketPickUpMv.PickUpTickets.Execute(null);

            //Assert
            Assert.AreEqual(VISIBLE, _ticketPickUpMv.AuthorizationVisibility);
            Assert.AreEqual(ClientManager.OverRideType.EventBlock, ClientManager.OverrideType);
        }
        #endregion
    }
}

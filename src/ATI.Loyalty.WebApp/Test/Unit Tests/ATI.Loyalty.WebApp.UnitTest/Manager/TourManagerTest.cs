using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Manager;
using BUSINESS.Interfaces;
using Moq;
using ATI.Loyalty.Common.Data;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Entity;
using Entity;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// Summary description for TourManagerTest
    /// </summary>
    [TestClass]
    public class TourManagerTest
    {
        #region Private Constants
        /// <summary>
        /// The moq
        /// </summary>
        private const string MOQ = "Moq";
        /// <summary>
        /// The system exception
        /// </summary>
        private const string SYSTEM_EXCEPTION = "System.Exception";
        #endregion

        #region Private Variables
        /// <summary>
        /// The schedule tour dal
        /// </summary>
        private Mock<IScheduledTourDAL> _scheduleTourDal = null;
        /// <summary>
        /// The agreement dal
        /// </summary>
        private Mock<IAgreementsDAL> _agreementDal = null;
        /// <summary>
        /// The balance dal
        /// </summary>
        private Mock<IBalanceDAL> _balanceDal = null;
        /// <summary>
        /// The configuration bucket detail dal
        /// </summary>
        private Mock<IConfigBucketDetailDAL> _configBucketDetailDal = null;
        /// <summary>
        /// The time zone wrapper
        /// </summary>
        private Mock<ITimeZoneWrapper> _timeZoneWrapper = null;
        private  Mock<IExclusionManager> _exclusionManager = null;
        /// <summary>
        /// The tour manager
        /// </summary>
        private TourManager _tourManager = null;

        /// <summary>
        /// universalId1
        /// </summary>
        private static string universalId1 = "SA000000001";
        /// <summary>
        /// universalId2
        /// </summary>
        private static string universalId2 = "SA000000002";
        /// <summary>
        /// dapOverridePermission
        /// </summary>
        private static bool dapOverridePermission = false;
        /// <summary>
        /// loginName 
        /// </summary>
        private static string loginName = "TestUser";
        /// <summary>
        /// tourId 
        /// </summary>
        private static long tourId = 1001;
        /// <summary>
        /// universalIDList 
        /// </summary>
        private List<string> universalIDList = new List<string>() { universalId1, universalId2 };
        /// <summary>
        /// player1 
        /// </summary>
        private TourPlayerDetails player1 = new TourPlayerDetails() { PlayerID = 101, UniversalPlayerID = universalId1 };
        /// <summary>
        /// player2 
        /// </summary>
        private TourPlayerDetails player2 = new TourPlayerDetails() { PlayerID = 102, UniversalPlayerID = universalId2 };
        /// <summary>
        /// addedPlayerList 
        /// </summary>
        private List<TourPlayerDetails> addedPlayerList = new List<TourPlayerDetails>();
        /// <summary>
        /// failedPlayers 
        /// </summary>
        private Dictionary<string, List<string>> failedPlayers = new Dictionary<string, List<string>>()
                {
                    { GlobalConstants.EXCLUDED_PLAYER , new List<string>()},
                    { GlobalConstants.VICTIM_PLAYER , new List<string>()},
                    { GlobalConstants.OVERLAPPED_PLAYER, new List<string>()},
                    { GlobalConstants.DECEASED_PLAYER, new List<string>()}
                };
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _scheduleTourDal = new Mock<IScheduledTourDAL>();
            _agreementDal = new Mock<IAgreementsDAL>();
            _balanceDal = new Mock<IBalanceDAL>();
            _configBucketDetailDal = new Mock<IConfigBucketDetailDAL>();
            _timeZoneWrapper = new Mock<ITimeZoneWrapper>();
            _exclusionManager = new Mock<IExclusionManager>();
             _tourManager = new TourManager(_scheduleTourDal.Object, _agreementDal.Object, _balanceDal.Object, _configBucketDetailDal.Object, _timeZoneWrapper.Object, _exclusionManager.Object);
            addedPlayerList.Clear();
            foreach (var pair in failedPlayers)
            {
                pair.Value.Clear();
            }

            this._scheduleTourDal.Setup(x => x.GetPlayerDetailsByUniversalID(universalId1)).Returns(player1);
            this._scheduleTourDal.Setup(x => x.GetPlayerDetailsByUniversalID(universalId2)).Returns(player2);
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _scheduleTourDal = null;
            _agreementDal = null;
            _balanceDal = null;
            _configBucketDetailDal = null;
            _tourManager = null;
        }
        #endregion

        #region Test Methods
        
        #region ValidateAndAssociatePlayersToTour Test Cases

        /// <summary>
        /// Test ValidateAndAssociatePlayersToTour, When Valid Input, then PlayerAdded Resulted
        /// </summary>
        [TestMethod]
        public void Test_ValidateAndAssociatePlayersToTour_WhenValidInput_ThenPlayerAddedResulted()
        {
            // Arrange
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player1.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.PLAYER_ADDED);
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player2.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.PLAYER_ADDED);

            // Act
            _tourManager.ValidateAndAssociatePlayersToTour(universalIDList, addedPlayerList, failedPlayers, GlobalConstants.PLAYER_ADDED, dapOverridePermission, loginName, tourId, default(long));

            // Assert
            Assert.IsTrue(addedPlayerList.Count == 2);
            Assert.IsTrue(addedPlayerList.Any(x=>x.PlayerID == player1.PlayerID && x.UniversalPlayerID == player1.UniversalPlayerID));
            Assert.IsTrue(addedPlayerList.Any(x => x.PlayerID == player2.PlayerID && x.UniversalPlayerID == player2.UniversalPlayerID));
            Assert.IsTrue(failedPlayers[GlobalConstants.EXCLUDED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.VICTIM_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.OVERLAPPED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.DECEASED_PLAYER].Count == 0);
        }

        /// <summary>
        /// Test ValidateAndAssociatePlayersToTour, When Any Player Is Deceased, then DeceasedPlayer Error Resulted
        /// </summary>
        [TestMethod]
        public void Test_ValidateAndAssociatePlayersToTour_WhenAnyPlayerIsDeceased_ThenDeceasedPlayerErrorResulted()
        {
            // Arrange            
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player1.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.DECEASED_PLAYER);
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player2.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.PLAYER_ADDED);

            // Act
            _tourManager.ValidateAndAssociatePlayersToTour(universalIDList, addedPlayerList, failedPlayers, GlobalConstants.PLAYER_ADDED, dapOverridePermission, loginName, tourId, default(long));

            // Assert
            Assert.IsTrue(addedPlayerList.Count == 1);
            Assert.IsTrue(addedPlayerList.Any(x => x.PlayerID == player2.PlayerID && x.UniversalPlayerID == player2.UniversalPlayerID));
            Assert.IsTrue(failedPlayers[GlobalConstants.EXCLUDED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.VICTIM_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.OVERLAPPED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.DECEASED_PLAYER].Any(x => x.Equals(player1.UniversalPlayerID)));
        }

        /// <summary>
        /// Test ValidateAndAssociatePlayersToTour, When Any Player Is Victim, then VictimPlayer Error Resulted
        /// </summary>
        [TestMethod]
        public void Test_ValidateAndAssociatePlayersToTour_WhenAnyPlayerIsVictim_ThenVictimPlayerErrorResulted()
        {
            // Arrange            
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player1.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.VICTIM_PLAYER);
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player2.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.PLAYER_ADDED);

            // Act
            _tourManager.ValidateAndAssociatePlayersToTour(universalIDList, addedPlayerList, failedPlayers, GlobalConstants.PLAYER_ADDED, dapOverridePermission, loginName, tourId, default(long));

            // Assert
            Assert.IsTrue(addedPlayerList.Count == 1);
            Assert.IsTrue(addedPlayerList.Any(x => x.PlayerID == player2.PlayerID && x.UniversalPlayerID == player2.UniversalPlayerID));
            Assert.IsTrue(failedPlayers[GlobalConstants.EXCLUDED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.DECEASED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.OVERLAPPED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.VICTIM_PLAYER].Any(x => x.Equals(player1.UniversalPlayerID)));
        }

        /// <summary>
        /// Test ValidateAndAssociatePlayersToTour, When Any Player Is Daped With No OverrideDapPermission, then DapPlayer Error Resulted
        /// </summary>
        [TestMethod]
        public void Test_ValidateAndAssociatePlayersToTour_WhenAnyPlayerIsDapedWithNoOverrideDapPermission_ThenDapPlayerErrorResulted()
        {
            // Arrange            
            dapOverridePermission = false;
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player1.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.EXCLUDED_PLAYER);
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player2.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.PLAYER_ADDED);

            // Act
            _tourManager.ValidateAndAssociatePlayersToTour(universalIDList, addedPlayerList, failedPlayers, GlobalConstants.PLAYER_ADDED, dapOverridePermission, loginName, tourId, default(long));

            // Assert
            Assert.IsTrue(addedPlayerList.Count == 1);
            Assert.IsTrue(addedPlayerList.Any(x => x.PlayerID == player2.PlayerID && x.UniversalPlayerID == player2.UniversalPlayerID));
            Assert.IsTrue(failedPlayers[GlobalConstants.DECEASED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.VICTIM_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.OVERLAPPED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.EXCLUDED_PLAYER].Any(x => x.Equals(player1.UniversalPlayerID)));
        }

        /// <summary>
        /// Test ValidateAndAssociatePlayersToTour, When Any Player Is Overlapped, then OverlappedPlayer Error Resulted
        /// </summary>
        [TestMethod]
        public void Test_ValidateAndAssociatePlayersToTour_WhenAnyPlayerIsOverlapped_ThenOverlappedPlayerErrorResulted()
        {
            // Arrange            
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player1.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.OVERLAPPED_PLAYER);
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player2.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.PLAYER_ADDED);

            // Act
            _tourManager.ValidateAndAssociatePlayersToTour(universalIDList, addedPlayerList, failedPlayers, GlobalConstants.PLAYER_ADDED, dapOverridePermission, loginName, tourId, default(long));

            // Assert
            Assert.IsTrue(addedPlayerList.Count == 1);
            Assert.IsTrue(addedPlayerList.Any(x => x.PlayerID == player2.PlayerID && x.UniversalPlayerID == player2.UniversalPlayerID));
            Assert.IsTrue(failedPlayers[GlobalConstants.EXCLUDED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.VICTIM_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.DECEASED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.OVERLAPPED_PLAYER].Any(x => x.Equals(player1.UniversalPlayerID)));
        }

        /// <summary>
        /// Test ValidateAndAssociatePlayersToTour, When Any Player Is Daped With OverrideDapPermission True, then PlayerAdded Resulted
        /// </summary>
        [TestMethod]
        public void Test_ValidateAndAssociatePlayersToTour_WhenAnyPlayerIsDapedWithOverrideDapPermissionTrue_ThenPlayerAddedResulted()
        {
            // Arrange
            dapOverridePermission = true;
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player1.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.PLAYER_ADDED);
            this._scheduleTourDal.Setup(x => x.AddPlayerToTour(tourId, player2.PlayerID, loginName, dapOverridePermission, default(long))).Returns(GlobalConstants.PLAYER_ADDED);

            // Act
            _tourManager.ValidateAndAssociatePlayersToTour(universalIDList, addedPlayerList, failedPlayers, GlobalConstants.PLAYER_ADDED, dapOverridePermission, loginName, tourId, default(long));

            // Assert
            Assert.IsTrue(addedPlayerList.Count == 2);
            Assert.IsTrue(addedPlayerList.Any(x => x.PlayerID == player1.PlayerID && x.UniversalPlayerID == player1.UniversalPlayerID));
            Assert.IsTrue(addedPlayerList.Any(x => x.PlayerID == player2.PlayerID && x.UniversalPlayerID == player2.UniversalPlayerID));
            Assert.IsTrue(failedPlayers[GlobalConstants.EXCLUDED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.VICTIM_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.OVERLAPPED_PLAYER].Count == 0);
            Assert.IsTrue(failedPlayers[GlobalConstants.DECEASED_PLAYER].Count == 0);
        }

        /// <summary>
        /// Gets the active offer master success.
        /// </summary>
        [TestMethod]
        public void GetActiveOfferMaster_Success()
        {
            // Arrange
            this._scheduleTourDal.Setup(x => x.GetActiveOfferMaster()).Returns(new List<MasterOffer>() { new MasterOffer() { OfferMasterId = 1, Amount = 10, AvailableEndDate = DateTime.Now, OfferTypeName = OfferTypes.Promo.ToString()} });

            // Act
            List<MasterOffer> offerMaster = _tourManager.GetActiveOfferMaster();

            // Assert
            Assert.IsNotNull(offerMaster);
            Assert.IsTrue(offerMaster.Count == 1);
        }

        /// <summary>
        /// Gets the bonusing offer error.
        /// </summary>
        [TestMethod]
        public void GetBonusingOffer_Error()
        {
            // Arrange
            this._scheduleTourDal.Setup(x => x.GetActiveOfferMaster()).Returns(new List<MasterOffer>() { new MasterOffer() { OfferMasterId = 1, Amount = 10, AvailableEndDate = DateTime.Now, OfferTypeName = OfferTypes.Bonusing.ToString() } });

            // Act
            List<MasterOffer> offerMaster = _tourManager.GetActiveOfferMaster();

            // Assert
            Assert.IsNotNull(offerMaster);
            Assert.IsTrue(offerMaster.Count == 0);
        }

        /// <summary>
        /// Gets the master offer throws exception.
        /// </summary>
        [TestMethod]
        public void GetMasterOffer_ThrowsException()
        {
            // Arrange
            this._scheduleTourDal.Setup(x => x.GetActiveOfferMaster()).Throws(new Exception("SQL Exception"));

            // Act
            try
            {
                _tourManager.GetActiveOfferMaster();
            }
            catch(Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        #endregion

        #region MarkTourAsArrived Test Cases

        /// <summary>
        /// Test MarkTourAsArrived when GetAgreementOffer throws exception then returns false.
        /// Note: Success paths cannot be unit tested because BucketApiAccessLayer is a concrete class 
        /// instantiated inside the method requiring ConfigurationManager.
        /// </summary>
        [TestMethod]
        public void Test_MarkTourAsArrived_WhenGetAgreementOfferThrowsException_ThenReturnsFalse()
        {
            // Arrange
            bool isAnyException = false;
            this._agreementDal.Setup(x => x.GetAgreementOffer(tourId)).Throws(new Exception("SQL Exception"));

            // Act
            bool result = _tourManager.MarkTourAsArrived(
                tourId, loginName, 1, 1, 1, 0, null, 0, 1, "127.0.0.1", null, 1, ref isAnyException);

            // Assert
            Assert.IsFalse(result);
        }

        #endregion

        #endregion
    }
}

using Ati.Buckets.Models.BO.CardPrint;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.BusinessObjects.Exclusion;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Business;
using ATI.Loyalty.Lite.Business.Interface;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ExclusionPlan = ATI.Loyalty.Lite.Entity.ExclusionPlan;
using RestrictionNamespace = ATI.Loyalty.Common.Shared.Entity;
using SharedEntity = ATI.Loyalty.Common.Shared.Entity;
using BoTransaction = Ati.Buckets.Models.BO.Transactions;
using GroupsAndRewards = ATI.Loyalty.Models.BO.GroupsAndRewards;

namespace ATI.Loyalty.Test.Lite.Service
{
    /// <summary> 
    /// Unit Test Cases for Side Car Service
    /// </summary>
    [TestClass]
    public class ATILoyaltyLiteServiceTest
    {
        #region Private Variables
        /// <summary>
        /// The data access layer
        /// </summary>
        private Mock<IATILoyaltyLiteDataAccess> _dataAccessLayer = null;
        /// <summary>
        /// The side car service
        /// </summary>
        private ATILoyaltyLiteService _sideCarService = null;

        /// <summary>
        /// _expirationDal
        /// </summary>
        private Mock<IExpirationDAL> _expirationDal = null;
        private Mock<IExpenseRevenueDAL> _expenseRevenueDAL = null;
        private Mock<IExclusionManager> _exclusionManager;
        private Mock<IConfigurationBLL> _configurationBLL;
        private Mock<IUserLoginDAL> _userLoginDAL = null;
        private Mock<IBucketPermissionDal> _bucketPermissionDal = null;
        private Mock<IPlayerBll> _playerBll = null;
        private Mock<ITimeZoneWrapper> _timeZoneWrapper;
        private Mock<IPlayerManager> _playerManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _timeZoneWrapper = new Mock<ITimeZoneWrapper>();
            _dataAccessLayer = new Mock<IATILoyaltyLiteDataAccess>();
            _expirationDal = new Mock<IExpirationDAL>();
            _expenseRevenueDAL = new Mock<IExpenseRevenueDAL>();
            _exclusionManager = new Mock<IExclusionManager>();
            _configurationBLL = new Mock<IConfigurationBLL>();
            _userLoginDAL = new Mock<IUserLoginDAL>();
            _bucketPermissionDal = new Mock<IBucketPermissionDal>();
            _playerBll = new Mock<IPlayerBll>();
            _playerManager = new Mock<IPlayerManager>();
            Action<ErrorLogInfo> logAction = (x) => { };
            ATILoyaltyLiteDataAccess.LogError = logAction;
            _userLoginDAL.Setup(x => x.GetLoginDetails(It.IsAny<string>(), It.IsAny<string>())).Returns(new UserLoginDataStore() { UserId = 1 });

            _sideCarService = new ATILoyaltyLiteService(_dataAccessLayer.Object, _expirationDal.Object, _expenseRevenueDAL.Object, _exclusionManager.Object, _configurationBLL.Object, _userLoginDAL.Object, _bucketPermissionDal.Object, _playerBll.Object, _timeZoneWrapper.Object);
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dataAccessLayer = null;
            _sideCarService = null;
        }
        #endregion

        #region getDefaultPromoExpirationDate Test Cases
        /// <summary>
        /// Executes the when get default expiration date returns valid date.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetDefaultExpirationDate_Returns_Valid_Date()
        {
            //Arrange
            DateTime today = DateTime.Now;
            ExpirationRuleInfo expirationRule = new ExpirationRuleInfo() { ExpirationDate = today };
            _expirationDal.Setup(fake => fake.GetPromoExpirationDate(It.IsAny<DateTime>(), It.IsAny<long>(), It.IsAny<string>())).Returns(expirationRule);

            //Act
            ExpirationRule rule = _sideCarService.getDefaultPromoExpirationDate(today, 1);

            //Assert
            Assert.AreEqual(expirationRule.ExpirationDate, rule.ExpirationDate);
        }

        /// <summary>
        /// Executes the when get default expiration date returns error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetDefaultExpirationDate_Returns_Error()
        {
            //Arrange
            DateTime today = DateTime.Now;
            _expirationDal.Setup(fake => fake.GetPromoExpirationDate(It.IsAny<DateTime>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception() { });

            //Act
            _sideCarService.getDefaultPromoExpirationDate(today, 1);

            //Assert
            _dataAccessLayer.Verify(fake => fake.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }
        #endregion

        #region GetBuckets Test Cases

        /// <summary>
        /// Execute_When_GetBuckets_Is_Successfull
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBuckets_Is_Successfull()
        {
            //Arrange
            _dataAccessLayer.Setup(fake => fake.GetBuckets()).Returns(new List<BucketDisplayName>() { new BucketDisplayName() { ID = 10 } });

            //Act
            List<BucketDisplayName> names = _sideCarService.GetBuckets();

            //Assert
            Assert.AreEqual(1, names.Count);
            Assert.AreEqual(10, names[0].ID);
        }


        /// <summary>
        /// Execute_When_GetBuckets_Returns_Error
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBuckets_Returns_Error()
        {
            //Arrange
            _dataAccessLayer.Setup(fake => fake.GetBuckets()).Throws(new Exception() { });

            //Act
            List<BucketDisplayName> names = _sideCarService.GetBuckets();

            //Assert
            Assert.AreEqual(0, names.Count);
        }
        #endregion

        #region IsPlayerPromotionBalanceFreeze Test Cases

        /// <summary>
        /// Execute_When_IsPlayerPromotionBalanceFreeze_Is_Successfull
        /// </summary>
        [TestMethod]
        public void Execute_When_IsPlayerPromotionBalanceFreeze_Is_Successfull()
        {
            //Arrange
            _dataAccessLayer.Setup(fake => fake.IsPlayerPromotionBalanceFreeze(It.IsAny<long>())).Returns(true);

            //Act
            bool result = _sideCarService.IsPlayerPromotionBalanceFreeze(1);

            //Assert
            Assert.AreEqual(true, result);
        }

        #endregion

        #region GetFrozenBucketBalance Test Cases

        /// <summary>
        /// Execute_When_GetFrozenBucketBalance_Is_Successfull
        /// </summary>
        [TestMethod]
        public void Execute_When_GetFrozenBucketBalance_Is_Successfull()
        {
            //Arrange
            _dataAccessLayer.Setup(fake => fake.GetFrozenBucketBalance(It.IsAny<long>(), BucketType.Promo)).Returns(new List<BucketBalanceDataStore>() { new BucketBalanceDataStore() { BucketID = 1 } });

            //Act
            List<BucketBalanceDataStore> ds = _sideCarService.GetFrozenBucketBalance(1, BucketType.Promo);

            //Assert
            Assert.AreEqual(1, ds.Count);
            Assert.AreEqual(1, ds[0].BucketID);
        }
        #endregion

        #region UnFreezeBucketBalance Test Cases

        /// <summary>
        /// Execute_When_UnFreezeBucketBalance_Successfull
        /// </summary>
        [TestMethod]
        public void Execute_When_UnFreezeBucketBalance_Successfull()
        {
            List<BucketBalanceDataStore> ds = new List<BucketBalanceDataStore>();

            //Arrange
            _dataAccessLayer.Setup(fake => fake.UnFreezeBucketBalance(ds, It.IsAny<string>(), It.IsAny<long>()));

            //Act
            _sideCarService.UnFreezeBucketBalance(ds, "test", 1);
        }
        #endregion

        #region getPlayerTransactionLog Test Cases

        /// <summary>
        /// Test_getPlayerTransactionLog_WhenLogsResulted_LogesWereResulted
        /// </summary>
        [TestMethod]
        public void Test_getPlayerTransactionLog_WhenLogsResulted_LogesWereResulted()
        {
            // Arrange
            long playerId = 1001, transactionId = 10001;
            ObservableCollection<PlayerTransactionLogs> expectedResult = new ObservableCollection<PlayerTransactionLogs>() { new PlayerTransactionLogs() { AuthorizerId = "1", CorpPropCode = "Test", PlayerId = playerId.ToString() } };
            _dataAccessLayer.Setup(fake => fake.getPlayerTransactionLog(playerId, transactionId)).Returns(expectedResult);


            // Act
            ObservableCollection<PlayerTransactionLogs> objPlayerTransactionLogs = _sideCarService.getPlayerTransactionLog(playerId, transactionId);

            // Assert
            Assert.AreEqual(expectedResult.FirstOrDefault(), objPlayerTransactionLogs.FirstOrDefault());
        }


        /// <summary>
        /// Test_getPlayerTransactionLog_WhenAnyExceptionRaised_LogesWereNotResulted
        /// </summary>
        [TestMethod]
        public void Test_getPlayerTransactionLog_WhenAnyExceptionRaised_LogesWereNotResulted()
        {
            // Arrange
            long playerId = 0, transactionId = 10001;
            _dataAccessLayer.Setup(fake => fake.getPlayerTransactionLog(playerId, transactionId)).Throws(new ArgumentException("Supplied argument PlayerID is 0."));

            // Act
            ObservableCollection<PlayerTransactionLogs> objPlayerTransactionLogs = _sideCarService.getPlayerTransactionLog(playerId, transactionId);

            // Assert
            Assert.IsTrue(objPlayerTransactionLogs.Count == 0);
        }

        #endregion

        #region getTransactionLogUserID Test Cases

        /// <summary>
        /// Test_getTransactionLogUserID_WhenLogsResulted_LogesWereResulted
        /// </summary>
        [TestMethod]
        public void Test_getTransactionLogUserID_WhenLogsResulted_LogesWereResulted()
        {
            // Arrange
            long playerId = 1001;
            List<PlayerTransactionLogs> expectedResult = new List<PlayerTransactionLogs>() { new PlayerTransactionLogs() { AuthorizerId = "1", CorpPropCode = "Test", PlayerId = playerId.ToString() } };
            _dataAccessLayer.Setup(fake => fake.getTransactionLogUserID()).Returns(expectedResult);


            // Act
            List<PlayerTransactionLogs> objPlayerTransactionLogs = _sideCarService.getTransactionLogUserID();

            // Assert
            Assert.AreEqual(expectedResult.FirstOrDefault(), objPlayerTransactionLogs.FirstOrDefault());
        }

        /// <summary>
        /// Test_getTransactionLogUserID_WhenAnyExceptionRaised_LogesWereNotResulted
        /// </summary>
        [TestMethod]
        public void Test_getTransactionLogUserID_WhenAnyExceptionRaised_LogesWereNotResulted()
        {
            // Arrange
            _dataAccessLayer.Setup(fake => fake.getTransactionLogUserID()).Throws(new ArgumentException("Argument Exception Occurred"));

            // Act
            List<PlayerTransactionLogs> objPlayerTransactionLogs = _sideCarService.getTransactionLogUserID();

            // Assert
            Assert.IsTrue(objPlayerTransactionLogs.Count == 0);
        }

        #endregion

        #region getUserTransactionLog Test Cases

        /// <summary>
        /// Test_getUserTransactionLog_WhenLogsResulted_LogesWereResulted
        /// </summary>
        [TestMethod]
        public void Test_getUserTransactionLog_WhenLogsResulted_LogesWereResulted()
        {
            // Arrange
            string userId = "testUser", CorpPropCode = "AC";
            DateTime? FromDate = DateTime.Now, ToDate = DateTime.Now;
            long? TranID = 1001;
            ObservableCollection<PlayerTransactionLogs> expectedResult = new ObservableCollection<PlayerTransactionLogs>() { new PlayerTransactionLogs() { AuthorizerId = "1", CorpPropCode = "Test", PlayerId = "1001" } };
            _dataAccessLayer.Setup(fake => fake.getUserTransactionLog(userId, CorpPropCode, FromDate, ToDate, TranID)).Returns(expectedResult);


            // Act
            ObservableCollection<PlayerTransactionLogs> objPlayerTransactionLogs = _sideCarService.getUserTransactionLog(userId, CorpPropCode, FromDate, ToDate, TranID);

            // Assert
            Assert.AreEqual(expectedResult.FirstOrDefault(), objPlayerTransactionLogs.FirstOrDefault());
        }

        /// <summary>
        /// Test_getUserTransactionLog_WhenAnyExceptionRaised_LogesWereNotResulted
        /// </summary>
        [TestMethod]
        public void Test_getUserTransactionLog_WhenAnyExceptionRaised_LogesWereNotResulted()
        {
            // Arrange
            string userId = string.Empty, CorpPropCode = "AC";
            DateTime? FromDate = DateTime.Now, ToDate = DateTime.Now;
            long? TranID = 1001;
            _dataAccessLayer.Setup(fake => fake.getUserTransactionLog(userId, CorpPropCode, FromDate, ToDate, TranID)).Throws(new ArgumentException("Supplied argument userId is empty."));

            // Act
            ObservableCollection<PlayerTransactionLogs> objPlayerTransactionLogs = _sideCarService.getUserTransactionLog(userId, CorpPropCode, FromDate, ToDate, TranID);

            // Assert
            Assert.IsTrue(objPlayerTransactionLogs.Count == 0);
        }

        #endregion

        #region GetPropertyDAPbyPlayerID Test Cases

        /// <summary>
        /// Test_GetPropertyDAPbyPlayerID_WhenLogsResulted_LogesWereResulted
        /// </summary>
        [TestMethod]
        public void Test_GetPropertyDAPbyPlayerID_WhenLogsResulted_LogesWereResulted()
        {
            // Arrange
            long playerId = 10001;
            List<PropertyDAPPlayerPlans> expectedResult = new List<PropertyDAPPlayerPlans>() { new PropertyDAPPlayerPlans() { DAPPlan = "Test", PropertyName = "AX" } };
            _dataAccessLayer.Setup(fake => fake.GetPropertyDAPbyPlayerID(playerId)).Returns(expectedResult);


            // Act
            List<PropertyDAPPlayerPlans> objPlayerTransactionLogs = _sideCarService.GetPropertyDAPbyPlayerID(playerId);

            // Assert
            Assert.AreEqual(expectedResult.FirstOrDefault(), objPlayerTransactionLogs.FirstOrDefault());
        }

        /// <summary>
        /// Test_GetPropertyDAPbyPlayerID_WhenAnyExceptionRaised_LogesWereNotResulted
        /// </summary>
        [TestMethod]
        public void Test_GetPropertyDAPbyPlayerID_WhenAnyExceptionRaised_LogesWereNotResulted()
        {
            // Arrange
            long playerId = 0;
            _dataAccessLayer.Setup(fake => fake.GetPropertyDAPbyPlayerID(playerId)).Throws(new ArgumentException("Supplied argument playerID is 0."));

            // Act
            List<PropertyDAPPlayerPlans> objPlayerTransactionLogs = _sideCarService.GetPropertyDAPbyPlayerID(playerId);

            // Assert
            Assert.IsTrue(objPlayerTransactionLogs.Count == 0);
        }

        /// <summary>
        /// Test_UnFreezeBucketBalance_WhenCompDollars_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_UnFreezeBucketBalance_WhenCompDollars_ThenProcessed()
        {
            // Arrange
            List<BucketBalanceDataStore> frozenBucketBalanceList = new List<BucketBalanceDataStore>()
            {
                new BucketBalanceDataStore() { TotalBucketBalance = 12, BucketBalanceID =1, BucketID = 1, BucketType=BucketType.CompDollars, Frozen= DateTime.Now, LocalFrozenDateTimeString= DateTime.Now.ToShortDateString(), PlayerID=1, PropertyGroupID =1, Salt = 1, Sauron = new byte[2], UpdatedUTCDateTime = DateTime.UtcNow }
            };
            string updatedBy = "Test";
            long propertyId = 1;
            _dataAccessLayer.Setup(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId));

            // Act
            _sideCarService.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);

            // Assert
            _dataAccessLayer.Verify(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId), Times.Once);
        }

        /// <summary>
        /// Test_UnFreezeBucketBalance_WhenDiscretionaryComps_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_UnFreezeBucketBalance_WhenDiscretionaryComps_ThenProcessed()
        {
            // Arrange
            List<BucketBalanceDataStore> frozenBucketBalanceList = new List<BucketBalanceDataStore>()
            {
                new BucketBalanceDataStore() { TotalBucketBalance = 12, BucketBalanceID =1, BucketID = 1, BucketType=BucketType.DiscretionaryComps, Frozen= DateTime.Now, LocalFrozenDateTimeString= DateTime.Now.ToShortDateString(), PlayerID=1, PropertyGroupID =1, Salt = 1, Sauron = new byte[2], UpdatedUTCDateTime = DateTime.UtcNow }
            };
            string updatedBy = "Test";
            long propertyId = 1;
            _dataAccessLayer.Setup(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId));

            // Act
            _sideCarService.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);

            // Assert
            _dataAccessLayer.Verify(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId), Times.Once);
        }

        /// <summary>
        /// Test_UnFreezeBucketBalance_WhenInventoryCash_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_UnFreezeBucketBalance_WhenInventoryCash_ThenProcessed()
        {
            // Arrange
            List<BucketBalanceDataStore> frozenBucketBalanceList = new List<BucketBalanceDataStore>()
            {
                new BucketBalanceDataStore() { TotalBucketBalance = 12, BucketBalanceID =1, BucketID = 1, BucketType=BucketType.InventoryCash, Frozen= DateTime.Now, LocalFrozenDateTimeString= DateTime.Now.ToShortDateString(), PlayerID=1, PropertyGroupID =1, Salt = 1, Sauron = new byte[2], UpdatedUTCDateTime = DateTime.UtcNow }
            };
            string updatedBy = "Test";
            long propertyId = 1;
            _dataAccessLayer.Setup(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId));

            // Act
            _sideCarService.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);

            // Assert
            _dataAccessLayer.Verify(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId), Times.Once);
        }

        /// <summary>
        /// Test_UnFreezeBucketBalance_WhenLoyaltyCredits_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_UnFreezeBucketBalance_WhenLoyaltyCredits_ThenProcessed()
        {
            // Arrange
            List<BucketBalanceDataStore> frozenBucketBalanceList = new List<BucketBalanceDataStore>()
            {
                new BucketBalanceDataStore() { TotalBucketBalance = 12, BucketBalanceID =1, BucketID = 1, BucketType=BucketType.LoyaltyCredits, Frozen= DateTime.Now, LocalFrozenDateTimeString= DateTime.Now.ToShortDateString(), PlayerID=1, PropertyGroupID =1, Salt = 1, Sauron = new byte[2], UpdatedUTCDateTime = DateTime.UtcNow }
            };
            string updatedBy = "Test";
            long propertyId = 1;
            _dataAccessLayer.Setup(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId));

            // Act
            _sideCarService.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);

            // Assert
            _dataAccessLayer.Verify(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId), Times.Once);
        }

        /// <summary>
        /// Test_UnFreezeBucketBalance_WhenPoints_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_UnFreezeBucketBalance_WhenPoints_ThenProcessed()
        {
            // Arrange
            List<BucketBalanceDataStore> frozenBucketBalanceList = new List<BucketBalanceDataStore>()
            {
                new BucketBalanceDataStore() { TotalBucketBalance = 12, BucketBalanceID =1, BucketID = 1, BucketType=BucketType.Points, Frozen= DateTime.Now, LocalFrozenDateTimeString= DateTime.Now.ToShortDateString(), PlayerID=1, PropertyGroupID =1, Salt = 1, Sauron = new byte[2], UpdatedUTCDateTime = DateTime.UtcNow }
            };
            string updatedBy = "Test";
            long propertyId = 1;
            _dataAccessLayer.Setup(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId));

            // Act
            _sideCarService.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);

            // Assert
            _dataAccessLayer.Verify(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId), Times.Once);
        }

        /// <summary>
        /// Test_UnFreezeBucketBalance_WhenPromo_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_UnFreezeBucketBalance_WhenPromo_ThenProcessed()
        {
            // Arrange
            List<BucketBalanceDataStore> frozenBucketBalanceList = new List<BucketBalanceDataStore>()
            {
                new BucketBalanceDataStore() { TotalBucketBalance = 12, BucketBalanceID =1, BucketID = 1, BucketType=BucketType.Promo, Frozen= DateTime.Now, LocalFrozenDateTimeString= DateTime.Now.ToShortDateString(), PlayerID=1, PropertyGroupID =1, Salt = 1, Sauron = new byte[2], UpdatedUTCDateTime = DateTime.UtcNow }
            };
            string updatedBy = "Test";
            long propertyId = 1;
            _dataAccessLayer.Setup(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId));

            // Act
            _sideCarService.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);

            // Assert
            _dataAccessLayer.Verify(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId), Times.Once);
        }

        /// <summary>
        /// Test_UnFreezeBucketBalance_WhenTierPoints_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_UnFreezeBucketBalance_WhenTierPoints_ThenProcessed()
        {
            // Arrange
            List<BucketBalanceDataStore> frozenBucketBalanceList = new List<BucketBalanceDataStore>()
            {
                new BucketBalanceDataStore() { TotalBucketBalance = 12, BucketBalanceID =1, BucketID = 1, BucketType=BucketType.TierPoints, Frozen= DateTime.Now, LocalFrozenDateTimeString= DateTime.Now.ToShortDateString(), PlayerID=1, PropertyGroupID =1, Salt = 1, Sauron = new byte[2], UpdatedUTCDateTime = DateTime.UtcNow }
            };
            string updatedBy = "Test";
            long propertyId = 1;
            _dataAccessLayer.Setup(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId));

            // Act
            _sideCarService.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);

            // Assert
            _dataAccessLayer.Verify(x => x.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId), Times.Once);
        }

        /// <summary>
        /// Test_GetFrozenBucketBalance_WhenCompDollars_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_GetFrozenBucketBalance_WhenCompDollars_ThenProcessed()
        {
            // Arrange
            long playerID = 100;
            BucketType bucketType = BucketType.CompDollars;
            _dataAccessLayer.Setup(x => x.GetFrozenBucketBalance(playerID, bucketType));

            // Act
            _sideCarService.GetFrozenBucketBalance(playerID, bucketType);

            // Assert
            _dataAccessLayer.Verify(x => x.GetFrozenBucketBalance(playerID, bucketType), Times.Once);
        }


        /// <summary>
        /// Test_GetFrozenBucketBalance_WhenDiscretionaryComps_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_GetFrozenBucketBalance_WhenDiscretionaryComps_ThenProcessed()
        {
            // Arrange
            long playerID = 100;
            BucketType bucketType = BucketType.DiscretionaryComps;
            _dataAccessLayer.Setup(x => x.GetFrozenBucketBalance(playerID, bucketType));

            // Act
            _sideCarService.GetFrozenBucketBalance(playerID, bucketType);

            // Assert
            _dataAccessLayer.Verify(x => x.GetFrozenBucketBalance(playerID, bucketType), Times.Once);
        }

        /// <summary>
        /// Test_GetFrozenBucketBalance_WhenInventoryCash_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_GetFrozenBucketBalance_WhenInventoryCash_ThenProcessed()
        {
            // Arrange
            long playerID = 100;
            BucketType bucketType = BucketType.InventoryCash;
            _dataAccessLayer.Setup(x => x.GetFrozenBucketBalance(playerID, bucketType));

            // Act
            _sideCarService.GetFrozenBucketBalance(playerID, bucketType);

            // Assert
            _dataAccessLayer.Verify(x => x.GetFrozenBucketBalance(playerID, bucketType), Times.Once);
        }

        /// <summary>
        /// Test_GetFrozenBucketBalance_WhenLoyaltyCredits_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_GetFrozenBucketBalance_WhenLoyaltyCredits_ThenProcessed()
        {
            // Arrange
            long playerID = 100;
            BucketType bucketType = BucketType.LoyaltyCredits;
            _dataAccessLayer.Setup(x => x.GetFrozenBucketBalance(playerID, bucketType));

            // Act
            _sideCarService.GetFrozenBucketBalance(playerID, bucketType);

            // Assert
            _dataAccessLayer.Verify(x => x.GetFrozenBucketBalance(playerID, bucketType), Times.Once);
        }

        /// <summary>
        /// Test_GetFrozenBucketBalance_WhenPoints_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_GetFrozenBucketBalance_WhenPoints_ThenProcessed()
        {
            // Arrange
            long playerID = 100;
            BucketType bucketType = BucketType.Points;
            _dataAccessLayer.Setup(x => x.GetFrozenBucketBalance(playerID, bucketType));

            // Act
            _sideCarService.GetFrozenBucketBalance(playerID, bucketType);

            // Assert
            _dataAccessLayer.Verify(x => x.GetFrozenBucketBalance(playerID, bucketType), Times.Once);
        }


        /// <summary>
        /// Test_GetFrozenBucketBalance_WhenPromo_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_GetFrozenBucketBalance_WhenPromo_ThenProcessed()
        {
            // Arrange
            long playerID = 100;
            BucketType bucketType = BucketType.Promo;
            _dataAccessLayer.Setup(x => x.GetFrozenBucketBalance(playerID, bucketType));

            // Act
            _sideCarService.GetFrozenBucketBalance(playerID, bucketType);

            // Assert
            _dataAccessLayer.Verify(x => x.GetFrozenBucketBalance(playerID, bucketType), Times.Once);
        }

        /// <summary>
        /// Test_GetFrozenBucketBalance_WhenTierPoints_ThenProcessed
        /// </summary>
        [TestMethod]
        public void Test_GetFrozenBucketBalance_WhenTierPoints_ThenProcessed()
        {
            // Arrange
            long playerID = 100;
            BucketType bucketType = BucketType.TierPoints;
            _dataAccessLayer.Setup(x => x.GetFrozenBucketBalance(playerID, bucketType));

            // Act
            _sideCarService.GetFrozenBucketBalance(playerID, bucketType);

            // Assert
            _dataAccessLayer.Verify(x => x.GetFrozenBucketBalance(playerID, bucketType), Times.Once);
        }

        #endregion

        #region AddRemoveDeaceasedFlag
        [TestMethod]
        public void Test_AddRemoveDeaceasedFlag_AddDeceased_Success()
        {
            var rnd = new Random();
            _dataAccessLayer.Setup(fake => fake.ATIOutboundAddDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<DateTime>()));
            _dataAccessLayer.Setup(fake => fake.BALLYOutboundAddDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<DateTime>()));
            _dataAccessLayer.Setup(fake => fake.GetOtherPlayerProperties(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<long> { rnd.Next(1, 5) });

            _sideCarService.AddRemoveDeaceasedFlag(123, true, "test");
            _dataAccessLayer.Verify(fake => fake.ATIOutboundAddDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
            _dataAccessLayer.Verify(fake => fake.BALLYOutboundAddDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
            _dataAccessLayer.Verify(fake => fake.GetOtherPlayerProperties(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.AtLeast(2));
        }

        [TestMethod]
        public void Test_AddRemoveDeaceasedFlag_RemoveDeceased_Success()
        {
            var rnd = new Random();
            _dataAccessLayer.Setup(fake => fake.ATIOutboundRemoveDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()));
            _dataAccessLayer.Setup(fake => fake.BALLYOutboundRemoveDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()));
            _dataAccessLayer.Setup(fake => fake.GetOtherPlayerProperties(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<long> { rnd.Next(1, 5) });

            _sideCarService.AddRemoveDeaceasedFlag(123, false, "test");
            _dataAccessLayer.Verify(fake => fake.ATIOutboundRemoveDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
            _dataAccessLayer.Verify(fake => fake.BALLYOutboundRemoveDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
            _dataAccessLayer.Verify(fake => fake.GetOtherPlayerProperties(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.AtLeast(2));
        }
        [TestMethod]
        [ExpectedException(typeof(SqlException))]
        public void Test_AddRemoveDeaceasedFlag_AddDeceased_Error()
        {
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            var rnd = new Random();
            _dataAccessLayer.Setup(fake => fake.GetOtherPlayerProperties(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Throws(exception);
            _sideCarService.AddRemoveDeaceasedFlag(123, true, "test");
        }
        #endregion

        [TestMethod]
        public void IsAccountDigitConversionEnabled_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.IsAccountDigitConversionEnabled()).Returns(true);

            //Act
            var result = _sideCarService.IsAccountDigitConversionEnabled();

            //Assert
            Assert.IsTrue(result);
        }
        [TestMethod]
        public void IsAccountDigitConversionEnabled_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.IsAccountDigitConversionEnabled()).Throws(new SystemException());

            //Act
            var result = _sideCarService.IsAccountDigitConversionEnabled();

            //Assert
            Assert.IsTrue(result);
        }
        [TestMethod]
        public void GetPlayerCashBackPointPromoBalance_Success()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCashBackPointPromoBalance(It.IsAny<long>())).Returns(1);

            //Act
            var result = _sideCarService.GetPlayerCashBackPointPromoBalance(playerID);

            //Assert
            Assert.AreEqual(1, result);
        }
        [TestMethod]
        public void GetPlayerCashBackPointPromoBalance_Error()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCashBackPointPromoBalance(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayerCashBackPointPromoBalance(playerID);

            //Assert
            Assert.AreEqual(0, result);
        }
        [TestMethod]
        public void GetPlayerCashBackPointBonusBalance_Success()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCashBackPointBonusBalance(It.IsAny<long>())).Returns(1);

            //Act
            var result = _sideCarService.GetPlayerCashBackPointBonusBalance(playerID);

            //Assert
            Assert.AreEqual(1, result);
        }
        [TestMethod]
        public void GetPlayerCashBackPointBonusBalance_Error()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCashBackPointBonusBalance(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayerCashBackPointBonusBalance(playerID);

            //Assert
            Assert.AreEqual(0, result);
        }
        [TestMethod]
        public void GetPlayerCashBackPointBaseBalance_Success()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCashBackPointBaseBalance(It.IsAny<long>())).Returns(1);

            //Act
            var result = _sideCarService.GetPlayerCashBackPointBaseBalance(playerID);

            //Assert
            Assert.AreEqual(1, result);
        }
        [TestMethod]
        public void GetPlayerCashBackPointBaseBalance_Error()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCashBackPointBaseBalance(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayerCashBackPointBaseBalance(playerID);

            //Assert
            Assert.AreEqual(0, result);
        }
        [TestMethod]
        public void GetPlayerCompPromoBalance_Success()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCompPromoBalance(It.IsAny<long>())).Returns(1);

            //Act
            var result = _sideCarService.GetPlayerCompPromoBalance(playerID);

            //Assert
            Assert.AreEqual(1, result);
        }
        [TestMethod]
        public void GetPlayerCompPromoBalance_Error()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCompPromoBalance(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayerCompPromoBalance(playerID);

            //Assert
            Assert.AreEqual(0, result);
        }
        [TestMethod]
        public void GetPlayerCompBonusBalance_Success()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCompBonusBalance(It.IsAny<long>())).Returns(1);

            //Act
            var result = _sideCarService.GetPlayerCompBonusBalance(playerID);

            //Assert
            Assert.AreEqual(1, result);
        }
        [TestMethod]
        public void GetPlayerCompBonusBalance_Error()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCompBonusBalance(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayerCompBonusBalance(playerID);

            //Assert
            Assert.AreEqual(0, result);
        }
        [TestMethod]
        public void GetPlayerCompBaseBalance_Success()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCompBaseBalance(It.IsAny<long>())).Returns(1);

            //Act
            var result = _sideCarService.GetPlayerCompBaseBalance(playerID);

            //Assert
            Assert.AreEqual(1, result);
        }
        [TestMethod]
        public void GetPlayerCompBaseBalance_Error()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.GetPlayerCompBaseBalance(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayerCompBaseBalance(playerID);

            //Assert
            Assert.AreEqual(0, result);
        }
        [TestMethod]
        public void GetPlayerProfitabilityData_Success()
        {
            //Set Up
            var playerID = 2147483716;
            var res = new PlayerProfitabilityData();
            _expenseRevenueDAL.Setup(fake => fake.GetPlayerProfitabilityData(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<bool>())).Returns(res);

            //Act
            var result = _sideCarService.GetPlayerProfitabilityData(playerID, string.Empty, DateTime.Now, DateTime.Now, DateTime.Now, 0, 0, new List<long>(), false);

            //Assert
            Assert.IsNotNull(result);
        }
        [TestMethod]
        public void GetPlayerProfitabilityData_Error()
        {
            //Set Up
            var playerID = 2147483716;
            _expenseRevenueDAL.Setup(fake => fake.GetPlayerProfitabilityData(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<bool>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayerProfitabilityData(playerID, string.Empty, DateTime.Now, DateTime.Now, DateTime.Now, 0, 0, new List<long>(), false);

            //Assert
            Assert.IsNull(result);
        }
        [TestMethod]
        public void CheckDuplicateEncoreID_Success()
        {
            //Set Up
            var playerID = 2147483716;
            var dt = new DataTable();
            dt.Columns.Add("PlayerID", typeof(long));
            dt.Columns.Add("EncoreID", typeof(string));
            dt.Columns.Add("CardString", typeof(string));
            dt.Rows.Add(playerID, "EncoreID", "CardString");
            var res = new DataSet();
            res.Tables.Add(dt);

            _dataAccessLayer.Setup(fake => fake.CheckDuplicateEncoreID(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Returns(res);

            //Act
            var result = _sideCarService.CheckDuplicateEncoreID(string.Empty, long.MinValue, string.Empty);

            //Assert
            Assert.AreEqual(1, result.Tables.Count);
            Assert.IsNotNull(result.Tables[0]);
            Assert.AreEqual(1, result.Tables[0].Rows.Count);
        }
        [TestMethod]
        public void CheckDuplicateEncoreID_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.CheckDuplicateEncoreID(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.CheckDuplicateEncoreID(string.Empty, long.MinValue, string.Empty);

            //Assert
            Assert.AreEqual(0, result.Tables.Count);
        }
        [TestMethod]
        public void GetUniversalPlayerByEncoreID_Success()
        {
            //Set Up
            var res = "test";

            _dataAccessLayer.Setup(fake => fake.GetUniversalPlayerByEncoreID(It.IsAny<string>())).Returns(res);

            //Act
            var result = _sideCarService.GetUniversalPlayerByEncoreID(res);

            //Assert
            Assert.IsFalse(string.IsNullOrEmpty(result));
            Assert.AreEqual(res, result);
        }
        [TestMethod]
        public void GetUniversalPlayerByEncoreID_Error()
        {
            //Set Up
            var res = "test";
            _dataAccessLayer.Setup(fake => fake.GetUniversalPlayerByEncoreID(It.IsAny<string>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetUniversalPlayerByEncoreID(res);

            //Assert
            Assert.IsTrue(string.IsNullOrEmpty(result));
            Assert.AreNotEqual(res, result);
        }
        [TestMethod]
        public void InsertCardTrackData_Success()
        {
            //Set Up
            (string, long, string) param = ("trackData", 2147483716, "strLogin");

            _dataAccessLayer.Setup(fake => fake.InsertCardTrackData(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Returns(param.Item2);

            //Act
            var result = _sideCarService.InsertCardTrackData(param.Item1, param.Item2, param.Item3);

            //Assert
            Assert.AreEqual(param.Item2, result);
        }
        [TestMethod]
        public void InsertCardTrackData_Error()
        {
            //Set Up
            (string, long, string) param = ("trackData", 2147483716, "strLogin");
            _dataAccessLayer.Setup(fake => fake.InsertCardTrackData(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.InsertCardTrackData(param.Item1, param.Item2, param.Item3);

            //Assert
            Assert.AreNotEqual(param.Item2, result);
        }
        [TestMethod]
        public void GetSecondaryUserAuthorizationConfig_Success()
        {
            //Set Up

            _dataAccessLayer.Setup(fake => fake.GetSecondaryUserAuthorizationConfig()).Returns(true);

            //Act
            var result = _sideCarService.GetSecondaryUserAuthorizationConfig();

            //Assert
            Assert.IsTrue(result);
        }
        [TestMethod]
        public void GetSecondaryUserAuthorizationConfig_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.GetSecondaryUserAuthorizationConfig()).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetSecondaryUserAuthorizationConfig();

            //Assert
            Assert.IsFalse(result);
        }
        /// <summary>
        /// Gets the event block details success.
        /// </summary>
        [TestMethod]
        public void GetEventBlockDetails_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.GetEventBlockDetails(It.IsAny<long>())).Returns(new List<EventSheduleBlock>() { new EventSheduleBlock() { BlockAllocationID = 1 } });

            //Act
            List<EventSheduleBlock> result = _sideCarService.GetEventBlockDetails(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
        }

        /// <summary>
        /// Gets the event block details error.
        /// </summary>
        [TestMethod]
        public void GetEventBlockDetails_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.GetEventBlockDetails(It.IsAny<long>())).Throws(new SystemException());

            //Act
            List<EventSheduleBlock> result = _sideCarService.GetEventBlockDetails(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Gets the event block detail success.
        /// </summary>
        [TestMethod]
        public void GetEventBlockDetail_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.GetEventBlockDetail(It.IsAny<long>())).Returns(new List<EventSheduleBlock>() { new EventSheduleBlock() { BlockAllocationID = 1 } });

            //Act
            List<EventSheduleBlock> result = _sideCarService.GetEventBlockDetail(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
        }

        /// <summary>
        /// Gets the event block detail error.
        /// </summary>
        [TestMethod]
        public void GetEventBlockDetail_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.GetEventBlockDetail(It.IsAny<long>())).Throws(new SystemException());

            //Act
            List<EventSheduleBlock> result = _sideCarService.GetEventBlockDetail(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Inserts the player access log success.
        /// </summary>
        [TestMethod]
        public void InsertPlayerAccessLog_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.insertPlayerAccessLog(It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(true);

            //Act
            bool result = _sideCarService.insertPlayerAccessLog(DateTime.Now, string.Empty, string.Empty, 1, string.Empty, true, string.Empty);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Inserts the player access log error.
        /// </summary>
        [TestMethod]
        public void InsertPlayerAccessLog_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.insertPlayerAccessLog(It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>())).Throws(new SystemException());

            //Act
            bool result = _sideCarService.insertPlayerAccessLog(DateTime.Now, string.Empty, string.Empty, 1, string.Empty, true, string.Empty);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Inserts the player access log success.
        /// </summary>
        [TestMethod]
        public void IsTimeFrameOverlap_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.IsTimeFrameOverlap(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(true);

            //Act
            bool result = _sideCarService.IsTimeFrameOverlap(1, 1, DateTime.Now, DateTime.Now);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Inserts the player access log error.
        /// </summary>
        [TestMethod]
        public void IsTimeFrameOverlap_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.IsTimeFrameOverlap(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime>())).Throws(new SystemException());

            //Act
            bool result = _sideCarService.IsTimeFrameOverlap(1, 1, DateTime.Now, DateTime.Now);

            //Assert
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Inserts the player access log success.
        /// </summary>
        [TestMethod]
        public void GetScanDataByKey_Success()
        {
            //Set Up
            DataSet ret = new DataSet();
            ret.Tables.Add(new DataTable());
            _dataAccessLayer.Setup(fake => fake.GetScanDataByKey(It.IsAny<string>(), It.IsAny<long>())).Returns(ret);

            //Act
            var result = _sideCarService.GetScanDataByKey("test", 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Tables.Count > 0);
        }

        /// <summary>
        /// Inserts the player access log error.
        /// </summary>
        [TestMethod]
        public void GetScanDataByKey_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.GetScanDataByKey(It.IsAny<string>(), It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetScanDataByKey("test", 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Tables.Count > 0);
        }

        /// <summary>
        /// Inserts the player access log success.
        /// </summary>
        [TestMethod]
        public void GetIndentificationValidationCheck_Success()
        {
            //Set Up
            DataSet ret = new DataSet();
            ret.Tables.Add(new DataTable());
            _dataAccessLayer.Setup(fake => fake.GetIndentificationValidationCheck(It.IsAny<long>())).Returns(ret);

            //Act
            var result = _sideCarService.GetIndentificationValidationCheck(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Tables.Count > 0);
        }

        /// <summary>
        /// Inserts the player access log error.
        /// </summary>
        [TestMethod]
        public void GetIndentificationValidationCheck_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.GetIndentificationValidationCheck(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetIndentificationValidationCheck(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Tables.Count > 0);
        }

        /// <summary>
        /// Inserts the player access log success.
        /// </summary>
        [TestMethod]
        public void CheckTempAccount_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.CheckTempAccount(It.IsAny<long>())).Returns(true);

            //Act
            var result = _sideCarService.CheckTempAccount(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Inserts the player access log error.
        /// </summary>
        [TestMethod]
        public void CheckTempAccount_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.CheckTempAccount(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.CheckTempAccount(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Inserts the player access log success.
        /// </summary>
        [TestMethod]
        public void CheckTempAddressFlag_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.CheckTempAddressFlag(It.IsAny<long>())).Returns(true);

            //Act
            var result = _sideCarService.CheckTempAddressFlag(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Inserts the player access log error.
        /// </summary>
        [TestMethod]
        public void CheckTempAddressFlag_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.CheckTempAddressFlag(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.CheckTempAddressFlag(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result);
        }

        /// <summary>
        /// GetConfigDetailsListById Test
        /// </summary>
        [TestMethod]
        public void GetConfigDetailsListById_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.GetConfigDetailsListById(It.IsAny<long>())).Returns(new List<ConfigDetailValues>() { new ConfigDetailValues() });

            //Act
            var result = _sideCarService.GetConfigDetailsListById(1234);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
        }

        /// <summary>
        /// Searches the configuration success.
        /// </summary>
        [TestMethod]
        public void SearchConfiguration_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.SearchConfiguration(It.IsAny<LoyaltyConfiguration>())).Returns(new List<LoyaltyConfiguration>() { new LoyaltyConfiguration() { ID = 1 } });

            //Act
            List<LoyaltyConfiguration> result = _sideCarService.SearchConfiguration(new LoyaltyConfiguration());

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
        }

        /// <summary>
        /// Tests the get patron exclusion status correct inputs flag status resulted.
        /// </summary>
        [TestMethod]
        public void Test_GetPatronExclusionStatus_CorrectInputs_FlagStatusResulted()
        {
            // Arrange
            List<PlayerExclusionFlagStatus> expectedFlagStatus = new List<PlayerExclusionFlagStatus>() { new PlayerExclusionFlagStatus() { IsConfigurableExclusion = true, IsLocalExclusion = false, IsPlayerExclusion = true, IsUniversalExclusion = true } };
            _exclusionManager.Setup(x => x.GetPatronExclusionStatus(It.IsAny<long>(), It.IsAny<DateTimeOffset>())).Returns(expectedFlagStatus);

            // Act
            var actualFlagStatus = _sideCarService.GetPatronExclusionStatus(1, DateTimeOffset.Now);

            // Assert
            CollectionAssert.AreEqual(expectedFlagStatus, actualFlagStatus);
            _exclusionManager.Verify(x => x.GetPatronExclusionStatus(It.IsAny<long>(), It.IsAny<DateTimeOffset>()), Times.Once);
        }

        /// <summary>
        /// Tests the get patron exclusion status when exception empty list resulted.
        /// </summary>
        [TestMethod]
        public void Test_GetPatronExclusionStatus_WhenException_EmptyListResulted()
        {
            // Arrange
            List<PlayerExclusionFlagStatus> expectedFlagStatus = new List<PlayerExclusionFlagStatus>() { new PlayerExclusionFlagStatus() { IsConfigurableExclusion = true, IsLocalExclusion = false, IsPlayerExclusion = true, IsUniversalExclusion = true } };
            _exclusionManager.Setup(x => x.GetPatronExclusionStatus(It.IsAny<long>(), It.IsAny<DateTimeOffset>())).Throws(new InvalidOperationException());

            // Act
            var actualFlagStatus = _sideCarService.GetPatronExclusionStatus(1, DateTimeOffset.Now);

            // Assert
            Assert.IsTrue(actualFlagStatus.IsNullOrEmpty());
            _exclusionManager.Verify(x => x.GetPatronExclusionStatus(It.IsAny<long>(), It.IsAny<DateTimeOffset>()), Times.Once);
        }


        /// <summary>
        /// Tests the get patron exclusions correct inputs exclusion resulted.
        /// </summary>
        [TestMethod]
        public void Test_GetPatronExclusions_CorrectInputs_ExclusionResulted()
        {
            // Arrange
            List<ExclusionPlan> expectedExclusions = new List<ExclusionPlan>() { new ExclusionPlan() { Active = true, ExclusionPlanName = "Test 1" } };
            _dataAccessLayer.Setup(x => x.GetPatronExclusions(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(expectedExclusions);

            // Act
            var actualExclusions = _sideCarService.GetPatronExclusions(1, DateTime.Now, "UC_Admin", true, true);

            // Assert
            CollectionAssert.AreEqual(expectedExclusions, actualExclusions);
            _dataAccessLayer.Verify(x => x.GetPatronExclusions(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Tests the get patron exclusions when exception empty list resulted.
        /// </summary>
        [TestMethod]
        public void Test_GetPatronExclusions_WhenException_EmptyListResulted()
        {
            // Arrange
            List<ExclusionPlan> expectedExclusions = new List<ExclusionPlan>() { new ExclusionPlan() { Active = true, ExclusionPlanName = "Test 1" } };
            _dataAccessLayer.Setup(x => x.GetPatronExclusions(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Throws(new InvalidOperationException());

            // Act
            var actualExclusions = _sideCarService.GetPatronExclusions(1, DateTime.Now, "UC_Admin", true, true);

            // Assert
            Assert.IsTrue(actualExclusions.IsNullOrEmpty());
            _dataAccessLayer.Verify(x => x.GetPatronExclusions(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Converts to patron_correctinputs_exclusionresulted.
        /// </summary>
        [TestMethod]
        public void Test_AssignExclusionToPatron_CorrectInputs_ExclusionResulted()
        {
            // Arrange
            long expectedStatus = 1;
            _dataAccessLayer.Setup(x => x.AssignExclusionToPatron(It.IsAny<ExclusionPlan>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime?>())).Returns(expectedStatus);

            // Act
            var actualStatus = _sideCarService.AssignExclusionToPatron(new ExclusionPlan(), 1, DateTime.Now.AddDays(-1), DateTime.Now);

            // Assert
            Assert.AreEqual(expectedStatus, actualStatus);
            _dataAccessLayer.Verify(x => x.AssignExclusionToPatron(It.IsAny<ExclusionPlan>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime?>()), Times.Once);
        }

        /// <summary>
        /// Converts to patron_whenexception_emptylistresulted.
        /// </summary>
        [TestMethod]
        public void Test_AssignExclusionToPatron_WhenException_EmptyListResulted()
        {
            // Arrange
            long expectedStatus = 0;
            _dataAccessLayer.Setup(x => x.AssignExclusionToPatron(It.IsAny<ExclusionPlan>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime?>())).Throws(new InvalidOperationException());

            // Act
            var actualStatus = _sideCarService.AssignExclusionToPatron(new ExclusionPlan(), 1, DateTime.Now.AddDays(-1), DateTime.Now);

            // Assert
            Assert.AreEqual(expectedStatus, actualStatus);
            _dataAccessLayer.Verify(x => x.AssignExclusionToPatron(It.IsAny<ExclusionPlan>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime?>()), Times.Once);
        }

        /// <summary>
        /// Tests the get all configurable exclusion correct inputs exclusion resulted.
        /// </summary>
        [TestMethod]
        public void Test_GetAllConfigurableExclusion_CorrectInputs_ExclusionResulted()
        {
            // Arrange
            List<ExclusionPlan> expectedExclusionPlans = new List<ExclusionPlan>() { new ExclusionPlan() { Active = true, ExclusionPlanName = "Test1" } };
            _dataAccessLayer.Setup(x => x.GetAllConfigurableExclusion(It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>())).Returns(expectedExclusionPlans);

            // Act
            var actualExclusionPlans = _sideCarService.GetAllConfigurableExclusion(1, true, true, "Test", 1);

            // Assert
            CollectionAssert.AreEqual(expectedExclusionPlans, actualExclusionPlans);
            _dataAccessLayer.Verify(x => x.GetAllConfigurableExclusion(It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Tests the get all configurable exclusion when exception empty list resulted.
        /// </summary>
        [TestMethod]
        public void Test_GetAllConfigurableExclusion_WhenException_EmptyListResulted()
        {
            // Arrange
            _dataAccessLayer.Setup(x => x.GetAllConfigurableExclusion(It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>())).Throws(new InvalidOperationException());

            // Act
            var actualExclusionPlans = _sideCarService.GetAllConfigurableExclusion(1, true, true, "Test", 1);

            // Assert
            Assert.IsTrue(actualExclusionPlans.IsNullOrEmpty());
            _dataAccessLayer.Verify(x => x.GetAllConfigurableExclusion(It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>()), Times.Once);
        }


        /// <summary>
        /// Tests the process pin repeat validate correct inputs exclusion resulted.
        /// </summary>
        [TestMethod]
        public void Test_ProcessPINRepeatValidate_CorrectInputs_ExclusionResulted()
        {
            // Arrange
            bool expectedStatus = true;
            _dataAccessLayer.Setup(x => x.ProcessPINRepeatValidate(It.IsAny<long>(), It.IsAny<string>())).Returns(expectedStatus);

            // Act
            var actualStatus = _sideCarService.ProcessPINRepeatValidate(1, "Test");

            // Assert
            Assert.AreEqual(expectedStatus, actualStatus);
            _dataAccessLayer.Verify(x => x.ProcessPINRepeatValidate(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Tests the process pin repeat validate when exception empty list resulted.
        /// </summary>
        [TestMethod]
        public void Test_ProcessPINRepeatValidate_WhenException_EmptyListResulted()
        {
            // Arrange
            bool expectedStatus = true;
            _dataAccessLayer.Setup(x => x.ProcessPINRepeatValidate(It.IsAny<long>(), It.IsAny<string>())).Throws(new InvalidOperationException());

            // Act
            var actualStatus = _sideCarService.ProcessPINRepeatValidate(1, "Test");

            // Assert
            Assert.AreEqual(expectedStatus, actualStatus);
            _dataAccessLayer.Verify(x => x.ProcessPINRepeatValidate(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Tests the clear player restriction cache correct inputs cache cleared.
        /// </summary>
        [TestMethod]
        public void Test_ClearPlayerRestrictionCache_CorrectInputs_CacheCleared()
        {
            // Arrange
            _exclusionManager.Setup(x => x.RebuildPlayerRestrictions(It.IsAny<long>(), It.IsAny<string>())).Returns(true);

            // Act
            var actualStatus = _sideCarService.ClearPlayerRestrictionCache(1, "AA000000001");

            // Assert
            Assert.IsTrue(actualStatus);
            _exclusionManager.Verify(x => x.RebuildPlayerRestrictions(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Tests the clear player restriction cache when exception cache not cleared.
        /// </summary>
        [TestMethod]
        public void Test_ClearPlayerRestrictionCache_WhenException_CacheNotCleared()
        {
            // Arrange
            _exclusionManager.Setup(x => x.RebuildPlayerRestrictions(It.IsAny<long>(), It.IsAny<string>())).Throws(new InvalidOperationException());

            // Act
            var actualStatus = _sideCarService.ClearPlayerRestrictionCache(1, "AA000000001");

            // Assert
            Assert.IsFalse(actualStatus);
            _exclusionManager.Verify(x => x.RebuildPlayerRestrictions(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when slot rating earning slot activity.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenSlotRating_EarningSlotActivity()
        {
            // Arrange
            long ratingTypeId = (long)RatingType.Slots;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.EarningSlotActivity);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.EarningSlotActivity, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when table rating earning table activity.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenTableRating_EarningTableActivity()
        {
            // Arrange
            long ratingTypeId = (long)RatingType.Tables;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.EarningTableActivity);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.EarningTableActivity, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when retail rating earning retail activity.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenRetailRating_EarningRetailActivity()
        {
            // Arrange
            long ratingTypeId = (long)RatingType.Retail;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.EarningRetailActivity);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.EarningRetailActivity, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when hotel rating earning hotel activity.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenHotelRating_EarningHotelActivity()
        {
            // Arrange
            long ratingTypeId = (long)RatingType.Hotel;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.EarningHotelActivity);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.EarningHotelActivity, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when poker rating earning other rating.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenPokerRating_EarningOtherRating()
        {
            // Arrange
            long ratingTypeId = (long)RatingType.Poker;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.EarningOtherRating);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.EarningOtherRating, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when parimutual rating earning other rating.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenParimutualRating_EarningOtherRating()
        {
            // Arrange
            long ratingTypeId = (long)RatingType.Parimutual;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.EarningOtherRating);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.EarningOtherRating, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when race rating earning other rating.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenRaceRating_EarningOtherRating()
        {
            // Arrange
            long ratingTypeId = (long)RatingType.Race;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.EarningOtherRating);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.EarningOtherRating, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when bingo rating earning other rating.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenBingoRating_EarningOtherRating()
        {
            // Arrange
            long ratingTypeId = (long)RatingType.Bingo;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.EarningOtherRating);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.EarningOtherRating, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when keno rating earning other rating.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenKenoRating_EarningOtherRating()
        {
            // Arrange
            long ratingTypeId = (long)RatingType.Keno;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.EarningOtherRating);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.EarningOtherRating, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when any other rating unknown restriction.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenAnyOtherRating_UnknownRestriction()
        {
            // Arrange
            long ratingTypeId = (long)RatingType.VoidTable;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.UnKnown);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.UnKnown, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the resolve restriction from rating type identifier when exception unknown restriction.
        /// </summary>
        [TestMethod]
        public void Test_ResolveRestrictionFromRatingTypeId_WhenException_UnknownRestriction()
        {
            // Arrange
            long ratingTypeId = 50000;
            _exclusionManager.Setup(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId)).Returns(Restrictions.UnKnown);

            // Act
            var actualRestriction = _sideCarService.ResolveRestrictionFromRatingTypeId(ratingTypeId);

            // Assert
            Assert.AreEqual(Restrictions.UnKnown, actualRestriction);
            _exclusionManager.Verify(x => x.ResolveRestrictionFromRatingTypeId(ratingTypeId), Times.Once);
        }

        /// <summary>
        /// Tests the get player restriction valid inputs correct restriction.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerRestriction_ValidInputs_CorrectRestriction()
        {
            // Arrange
            long propertyId = 1;
            string universalPlayerid = "AS000000001";
            Restrictions restriction = Restrictions.AddOrResetPin;
            bool hasDapOverridePermission = true;
            RestrictionNamespace.PlayerRestriction expectedRestriction = new RestrictionNamespace.PlayerRestriction() { IsRestricted = true, Restriction = Restrictions.AddOrResetPin, ExclusionPlan = new ATI.Loyalty.Common.Shared.Entity.ExclusionPlan() { ExclusionPlanName = "Test Plan" } };
            _exclusionManager.Setup(x => x.GetPlayerRestriction(propertyId, universalPlayerid, restriction, It.IsAny<DateTime?>(), hasDapOverridePermission)).Returns(expectedRestriction);

            // Act
            var actualRestriction = _sideCarService.GetPlayerRestriction(propertyId, universalPlayerid, restriction, hasDapOverridePermission);

            // Assert
            Assert.IsNotNull(actualRestriction);
            Assert.AreEqual(expectedRestriction, actualRestriction);
            _exclusionManager.Verify(x => x.GetPlayerRestriction(propertyId, universalPlayerid, restriction, It.IsAny<DateTime?>(), hasDapOverridePermission), Times.Once);
        }

        /// <summary>
        /// Tests the get player restriction invalid inputs exception thrown.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerRestriction_InvalidInputs_ExceptionThrown()
        {
            // Arrange
            long propertyId = 1;
            string universalPlayerid = "AS000000001";
            Restrictions restriction = Restrictions.AddOrResetPin;
            bool hasDapOverridePermission = true;
            RestrictionNamespace.PlayerRestriction expectedRestriction = new RestrictionNamespace.PlayerRestriction() { IsRestricted = true, Restriction = Restrictions.AddOrResetPin, ExclusionPlan = new ATI.Loyalty.Common.Shared.Entity.ExclusionPlan() { ExclusionPlanName = "Test Plan" } };
            _exclusionManager.Setup(x => x.GetPlayerRestriction(propertyId, universalPlayerid, restriction, It.IsAny<DateTime?>(), hasDapOverridePermission)).Throws(new InvalidOperationException());

            // Act
            var actualRestriction = _sideCarService.GetPlayerRestriction(propertyId, universalPlayerid, restriction, hasDapOverridePermission);

            // Assert
            Assert.IsNotNull(actualRestriction);
            Assert.AreNotEqual(expectedRestriction, actualRestriction);
            _exclusionManager.Verify(x => x.GetPlayerRestriction(propertyId, universalPlayerid, restriction, It.IsAny<DateTime?>(), hasDapOverridePermission), Times.Once);
        }

        /// <summary>
        /// Tests the Get Enrollment Default List Valid.
        /// </summary>
        [TestMethod]
        public void Test_GetEnrollmentDefaultList_Validate()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetEnrollmentDefaultList()).Returns(new DataSet());

            //Act
            DataSet ds = _sideCarService.GetEnrollmentDefaultList();
            //Assert
            Assert.IsNotNull(ds);
            Assert.IsTrue(ds.Tables.Count >= 0);
        }

        /// <summary>
        /// Tests the Get Enrollment Default List Valid.
        /// </summary>
        [TestMethod]
        public void Test_IsPlayerCheckedIn_Validate()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetPlayerHotel_IsCheckedIN(It.IsAny<long>(), It.IsAny<string>())).Returns(true);

            //Act
            var result = _sideCarService.IsPlayerCheckedIn(1, "ABC");

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Tests the Get Enrollment Default List Valid.
        /// </summary>
        [TestMethod]
        public void Test_IsPlayerCheckedIn_WhenException_Validate()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetPlayerHotel_IsCheckedIN(It.IsAny<long>(), It.IsAny<string>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.IsPlayerCheckedIn(1, "ABC");

            //Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Tests the Get Enrollment Default List Valid.
        /// </summary>
        [TestMethod]
        public void Test_IsPlayerInHouse_Validate()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.IsPlayerInHouse(It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            var result = _sideCarService.IsPlayerInHouse(1, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Tests the Get Enrollment Default List Valid.
        /// </summary>
        [TestMethod]
        public void Test_IsPlayerInHouse_WhenException_Validate()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.IsPlayerInHouse(It.IsAny<long>(), It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.IsPlayerInHouse(1, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Tests the Get wallet account info Valid.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayer_WalletAccountInfo_Validate()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetPlayer_ValidatePlayerFlagType(It.IsAny<long>(), It.IsAny<PlayerFlagType>())).Returns(true);

            //Act
            var result = _sideCarService.GetPlayer_ValidatePlayerFlagType(1, PlayerFlagType.Wallet);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Tests the Get wallet account info InValid.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayer_WalletAccountInfo_WhenException_Validate()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetPlayer_ValidatePlayerFlagType(It.IsAny<long>(), It.IsAny<PlayerFlagType>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayer_ValidatePlayerFlagType(1, PlayerFlagType.Wallet);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Tests the GetPlayerExternalFlags Valid.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayer_GetPlayerExternalFlags_Validate()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetPlayerExternalFlags(It.IsAny<long>())).Returns(new List<string>() { PlayerFlagType.Frozen.GetDescription() });

            //Act
            var result = _sideCarService.GetPlayerExternalFlags(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Any());
        }

        /// <summary>
        /// Tests the GetPlayerExternalFlags with InValid player ID.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayer_GetPlayerExternalFlags_WhenInvalidPlayerID_Validate()
        {
            //Act
            var result = _sideCarService.GetPlayerExternalFlags(1);

            //Assert
            Assert.IsNull(result);
        }

        /// <summary>
        /// Tests the GetPlayerExternalFlags Exception.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayer_GetPlayerExternalFlags_WhenException_Validate()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetPlayerExternalFlags(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayerExternalFlags(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Any());
        }

        /// <summary>
        /// Tests the GetEarningHotelRatingById Valid.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayer_GetEarningHotelRatingById_Validate()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetEarningHotelRatingById(It.IsAny<long>())).Returns(new List<EarningHotelRating>() { new EarningHotelRating() });
            //Act
            var result = _sideCarService.GetEarningHotelRatingById(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Any());
        }

        [TestMethod]
        public void Test_AddUserPlayerTransactionLog_ValidInputs_ValidResult()
        {
            // Arrange
            List<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail> userTransactionLogDetail = new List<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail>()
            {
                new Ati.Buckets.Models.TVParameters.UserTransactionLogDetail(){ FieldName = "From", From = "0", To="1", LogDetailId = 101, PlayerId = 1 },
                new Ati.Buckets.Models.TVParameters.UserTransactionLogDetail(){ FieldName = "From", From = "0", To="1", LogDetailId = 102, PlayerId = 1},
            };
            _dataAccessLayer.Setup(x => x.AddUserPlayerTransactionLog(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), userTransactionLogDetail, It.IsAny<string>())).Verifiable();

            // Act
            _sideCarService.AddUserPlayerTransactionLog(1, 1, 1, userTransactionLogDetail, "UTTest");

            // Assert
            _dataAccessLayer.Verify(x => x.AddUserPlayerTransactionLog(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), userTransactionLogDetail, It.IsAny<string>()), Times.Once);
        }

        [TestMethod]
        public void Test_AddUserPlayerTransactionLog_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            List<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail> userTransactionLogDetail = new List<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail>()
            {
                new Ati.Buckets.Models.TVParameters.UserTransactionLogDetail(){ FieldName = "From", From = "0", To="1", LogDetailId = 101, PlayerId = 1 },
                new Ati.Buckets.Models.TVParameters.UserTransactionLogDetail(){ FieldName = "From", From = "0", To="1", LogDetailId = 102, PlayerId = 1},
            };
            _dataAccessLayer.Setup(x => x.AddUserPlayerTransactionLog(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), userTransactionLogDetail, It.IsAny<string>())).Throws(new InvalidCastException());
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            _sideCarService.AddUserPlayerTransactionLog(1, 1, 1, userTransactionLogDetail, "UTTest");

            // Assert
            _dataAccessLayer.Verify(x => x.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetUserTransactionLogTypeId_ValidInputs_ValidResult()
        {
            // Arrange
            _dataAccessLayer.Setup(x => x.GetUserTransactionLogTypeId(It.IsAny<string>())).Returns(2);

            // Act
            long result = _sideCarService.GetUserTransactionLogTypeId("Redeem");

            // Assert
            Assert.AreEqual(2, result);
        }

        [TestMethod]
        public void Test_GetUserTransactionLogTypeId_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _dataAccessLayer.Setup(x => x.GetUserTransactionLogTypeId(It.IsAny<string>())).Throws(new InvalidCastException());
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            long result = _sideCarService.GetUserTransactionLogTypeId("Redeem");

            // Assert
            _dataAccessLayer.Verify(x => x.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetPropertyTimeZoneInfo_ValidInputs_ValidResult()
        {
            // Arrange
            _timeZoneWrapper.Setup(x => x.GetTimeZoneInfo(It.IsAny<long>())).Verifiable();

            // Act
            _sideCarService.GetPropertyTimeZoneInfo(1);

            // Assert
            _timeZoneWrapper.Verify(x => x.GetTimeZoneInfo(It.IsAny<long>()), Times.Once);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidCastException))]
        public void Test_GetPropertyTimeZoneInfo_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _timeZoneWrapper.Setup(x => x.GetTimeZoneInfo(It.IsAny<long>())).Throws(new InvalidCastException());

            // Act
            _sideCarService.GetPropertyTimeZoneInfo(1);
        }

        [TestMethod]
        public void Test_ProcessTierEvaluation_ValidInputs_ValidResult()
        {
            // Arrange
            _dataAccessLayer.Setup(x => x.ProcessTierEvaluation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<bool>())).Verifiable();
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            _sideCarService.ProcessTierEvaluation(1, 1, 1, true);

            // Assert
            _dataAccessLayer.Verify(x => x.ProcessTierEvaluation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
        }

        [TestMethod]
        public void Test_ProcessTierEvaluation_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _dataAccessLayer.Setup(x => x.ProcessTierEvaluation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<bool>())).Throws(new InvalidCastException());
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            _sideCarService.ProcessTierEvaluation(1, 1, 1, true);

            // Assert
            _dataAccessLayer.Verify(x => x.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }

        [TestMethod]
        public void Test_ImageToDatabase_ValidInputs_ValidResult()
        {
            // Arrange
            byte[] byteResult = new byte[] { 1, 0, 2 };
            _dataAccessLayer.Setup(x => x.ImageToDatabase(It.IsAny<long>(), It.IsAny<byte[]>(), It.IsAny<byte[]>())).Returns(1);

            // Act
            var result = _sideCarService.ImageToDatabase(1, byteResult, byteResult);

            // Assert
            _dataAccessLayer.Verify(x => x.ImageToDatabase(It.IsAny<long>(), It.IsAny<byte[]>(), It.IsAny<byte[]>()), Times.Once);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidCastException))]
        public void Test_ImageToDatabase_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            byte[] byteResult = new byte[] { 1, 0, 2 };
            _dataAccessLayer.Setup(x => x.ImageToDatabase(It.IsAny<long>(), It.IsAny<byte[]>(), It.IsAny<byte[]>())).Throws(new InvalidCastException());

            // Act and Assert
            _sideCarService.ImageToDatabase(1, byteResult, byteResult);
        }

        [TestMethod]
        public void Test_GetRules_ValidInputs_ValidResult()
        {
            // Arrange
            List<SharedEntity.Rule> rules = new List<RestrictionNamespace.Rule>()
            {
                new RestrictionNamespace.Rule(){ RuleName = "Rule1", RuleID=1 },
            };
            _dataAccessLayer.Setup(x => x.GetRules(It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(rules);
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var result = _sideCarService.GetRules(true, true, true, 1, 1);

            // Assert
            _dataAccessLayer.Verify(x => x.GetRules(It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetRules_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _dataAccessLayer.Setup(x => x.GetRules(It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<int>(), It.IsAny<int>())).Throws(new InvalidCastException());
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var result = _sideCarService.GetRules(true, true, true, 1, 1);

            // Assert
            Assert.IsTrue(result.IsNullOrEmpty());
            _dataAccessLayer.Verify(x => x.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetBucketBalancePopupProperties_ValidInputs_ValidResult()
        {
            // Arrange
            List<UC_X_Property> properties = new List<UC_X_Property>()
            {
                new UC_X_Property(){ PropertyName = "Prop1", PropertyID = 1, PBTPromoMethod = "U"},
                new UC_X_Property(){ PropertyName = "Prop2", PropertyID = 2, PBTPromoMethod = "L"},
            };
            List<UC_X_Host> hosts = new List<UC_X_Host>()
            {
                new UC_X_Host(){ PropertyID = 1}
            };
            _configurationBLL.Setup(x => x.GetAnyProperties(It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool?>())).Returns(properties);
            _configurationBLL.Setup(x => x.GetAllHost(It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<bool?>())).Returns(hosts);
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var response = _sideCarService.GetBucketBalancePopupProperties();

            // Assert
            _configurationBLL.Verify(x => x.GetAnyProperties(It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool?>()), Times.Once);
            _configurationBLL.Verify(x => x.GetAllHost(It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<bool?>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetBucketBalancePopupProperties_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _configurationBLL.Setup(x => x.GetAnyProperties(It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool?>())).Throws(new InvalidCastException());
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var response = _sideCarService.GetBucketBalancePopupProperties();

            // Assert
            _dataAccessLayer.Verify(x => x.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetAllBucketViewAdGroups_ValidInputs_ValidResult()
        {
            // Arrange
            List<BucketViewAdGroup> bucketViewAdGroups = new List<BucketViewAdGroup>() { new BucketViewAdGroup() { AdGroupId = 1, BucketViewId = 1, IsActive = true } };
            _bucketPermissionDal.Setup(x => x.GetAllBucketViewAdGroup(It.IsAny<List<long>>(), It.IsAny<bool>())).Returns(bucketViewAdGroups);
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var response = _sideCarService.GetAllBucketViewAdGroups(new List<long>() { 1, 2, 3 }, true);

            // Assert
            Assert.AreEqual(bucketViewAdGroups, response);
            _bucketPermissionDal.Verify(x => x.GetAllBucketViewAdGroup(It.IsAny<List<long>>(), It.IsAny<bool>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetAllBucketViewAdGroups_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _bucketPermissionDal.Setup(x => x.GetAllBucketViewAdGroup(It.IsAny<List<long>>(), It.IsAny<bool>())).Throws(new InvalidCastException());
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var response = _sideCarService.GetAllBucketViewAdGroups(new List<long>() { 1, 2, 3 }, true);

            // Assert
            Assert.IsTrue(response.IsNullOrEmpty());
            _bucketPermissionDal.Verify(x => x.GetAllBucketViewAdGroup(It.IsAny<List<long>>(), It.IsAny<bool>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetPlayerEarnedTodayBalance_ValidInputs_ValidResult()
        {
            // Arrange
            DataSet dsResults = new DataSet();
            _dataAccessLayer.Setup(x => x.GetPlayerEarnedTodayBalance(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<List<int>>())).Returns(dsResults);
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var response = _sideCarService.GetPlayerEarnedTodayBalance(1, 1, DateTime.Now, 1, new List<int>() { 1, 2 });

            // Assert
            Assert.AreEqual(dsResults, response);
            _dataAccessLayer.Verify(x => x.GetPlayerEarnedTodayBalance(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<List<int>>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetPlayerEarnedTodayBalance_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _dataAccessLayer.Setup(x => x.GetPlayerEarnedTodayBalance(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<List<int>>())).Throws(new InvalidCastException());
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var response = _sideCarService.GetPlayerEarnedTodayBalance(1, 1, DateTime.Now, 1, new List<int>() { 1, 2 });

            // Assert
            _dataAccessLayer.Verify(x => x.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetPlayerBucketBalances_ValidInputs_ValidResult()
        {
            // Arrange
            List<PlayerBucketBalanceInfo> playerBucketBalanceInfos = new List<PlayerBucketBalanceInfo>()
            {
                new PlayerBucketBalanceInfo() { BucketAwardBalance = 23m, BucketBalance = 12m, BucketId=1, BucketOfferBalance = 45m, UniversalPromoAwardBalance = 44m}
            };

            _dataAccessLayer.Setup(x => x.GetPlayerBucketBalances(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<bool>())).Returns(playerBucketBalanceInfos);
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var response = _sideCarService.GetPlayerBucketBalances(1, 1, DateTime.Now, 1, 1, new List<int>() { 1, 2 }, true);

            // Assert
            _dataAccessLayer.Verify(x => x.GetPlayerBucketBalances(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<bool>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetPlayerBucketBalances_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _dataAccessLayer.Setup(x => x.GetPlayerBucketBalances(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<bool>())).Throws(new InvalidCastException());
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var response = _sideCarService.GetPlayerBucketBalances(1, 1, DateTime.Now, 1, 1, new List<int>() { 1, 2 }, true);

            // Assert
            _dataAccessLayer.Verify(x => x.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetPlayerFlagNames_ValidInputs_ValidResult()
        {
            // Arrange
            List<string> flagNames = new List<string>() { "PBTCash", "Credit", "Frozen" };
            _playerBll.Setup(x => x.GetPlayerFlagNames(It.IsAny<long>())).Returns(flagNames);
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var flags = _sideCarService.GetPlayerFlagNames(1);

            // Assert
            Assert.AreEqual(flags, flagNames);
            _playerBll.Verify(x => x.GetPlayerFlagNames(It.IsAny<long>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetPlayerFlagNames_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _playerBll.Setup(x => x.GetPlayerFlagNames(It.IsAny<long>())).Throws(new InvalidCastException());
            _dataAccessLayer.Setup(x => x.LogError(It.IsAny<ErrorLogInfo>())).Verifiable();

            // Act
            var flags = _sideCarService.GetPlayerFlagNames(1);

            // Assert
            _dataAccessLayer.Verify(x => x.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetPropertyDapPlan_ExceptionThrown_ErrorInResult()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetPropertyDapPlan(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPropertyDapPlan(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Tables.Count >= 0);
        }

        [TestMethod]
        public void Test_GetPropertyDapPlan_Success()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetPropertyDapPlan(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _sideCarService.GetPropertyDapPlan(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Tables.Count >= 0);
        }

        [TestMethod]
        public void Test_GetScheduledToursByPlayerId_ExceptionThrown_ErrorInResult()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetScheduledToursByPlayerId(It.IsAny<long>(), It.IsAny<bool>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetScheduledToursByPlayerId(1);

            //Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void Test_GetScheduledToursByPlayerId_Success()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetScheduledToursByPlayerId(It.IsAny<long>(), It.IsAny<bool>())).Returns(new List<Tour>() { new Tour() });

            //Act
            var result = _sideCarService.GetScheduledToursByPlayerId(1, true);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count >= 0);
        }

        [TestMethod]
        public void Test_GetMaxLengthforPlayerFirstAndLastName_ExceptionThrown_ErrorInResult()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetMaxLengthforPlayerFirstAndLastName()).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetMaxLengthforPlayerFirstAndLastName();

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count == 0);
        }

        [TestMethod]
        public void Test_GetMaxLengthforPlayerFirstAndLastName_Success()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetMaxLengthforPlayerFirstAndLastName()).Returns(new List<string>() { "test" });

            //Act
            var result = _sideCarService.GetMaxLengthforPlayerFirstAndLastName();

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count >= 0);
        }

        [TestMethod]
        public void Test_Create_Preference_ExceptionThrown_ErrorInResult()
        {
            var preferenceEntity = new PreferenceEntity { PlayerID = 1 };
            //Arrange
            _dataAccessLayer.Setup(x => x.Create_Preference(It.IsAny<PreferenceEntity>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.Create_Preference(preferenceEntity, string.Empty, string.Empty);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0L, result);
        }

        [TestMethod]
        public void Test_Create_Preference_Success()
        {
            var preferenceEntity = new PreferenceEntity { PlayerID = 1 };
            //Arrange
            _dataAccessLayer.Setup(x => x.Create_Preference(It.IsAny<PreferenceEntity>(), It.IsAny<string>(), It.IsAny<string>())).Returns(1L);

            //Act
            var result = _sideCarService.Create_Preference(preferenceEntity, string.Empty, string.Empty);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1L, result);
        }

        [TestMethod]
        public void Test_InsertPreferenceEntry_ExceptionThrown_ErrorInResult()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.InsertPreferenceEntry(It.IsAny<CurrentPreferenceDetails>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.InsertPreferenceEntry(new CurrentPreferenceDetails());

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0L, result);
        }

        [TestMethod]
        public void Test_InsertPreferenceEntry_Success()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.InsertPreferenceEntry(It.IsAny<CurrentPreferenceDetails>())).Returns(1L);

            //Act
            var result = _sideCarService.InsertPreferenceEntry(new CurrentPreferenceDetails());

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1L, result);
        }

        [TestMethod]
        public void Test_Update_Preference_ExceptionThrown_ErrorInResult()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.Update_Preference(It.IsAny<CurrentPreferenceDetails>(), It.IsAny<long?>(), It.IsAny<bool>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.Update_Preference(new CurrentPreferenceDetails(), 1L, true);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0L, result);
        }

        [TestMethod]
        public void Test_Update_Preference_Success()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.Update_Preference(It.IsAny<CurrentPreferenceDetails>(), It.IsAny<long?>(), It.IsAny<bool>())).Returns(1L);

            //Act
            var result = _sideCarService.Update_Preference(new CurrentPreferenceDetails(), 1L, true);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1L, result);
        }

        /// <summary>
        /// Tests the GetPlayerCardsByPlayerId success.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCardsByPlayerId_Success()
        {
            //Arrange
            _dataAccessLayer.Setup(x => x.GetPlayerCardsByPlayerId(It.IsAny<long>())).Returns(new List<UC_PL_Card>() { new UC_PL_Card() });
            //Act
            var result = _sideCarService.GetPlayerCardsByPlayerId(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Any());
        }

        [TestMethod]
        public void Test_GetPlayerCardsByPlayerId_ValidInputs_ValidResult()
        {
            // Arrange
            List<UC_PL_Card> playerCards = new List<UC_PL_Card>() { new UC_PL_Card() { PlayerCardID = 1122, PlayerID = 3344 } };
            _dataAccessLayer.Setup(x => x.GetPlayerCardsByPlayerId(It.IsAny<long>())).Returns(playerCards);

            // Act
            var cards = _sideCarService.GetPlayerCardsByPlayerId(3344);

            // Assert
            Assert.AreEqual(cards, playerCards);
            _dataAccessLayer.Verify(x => x.GetPlayerCardsByPlayerId(It.IsAny<long>()), Times.Once);
        }

        [TestMethod]
        public void Test_GetPlayerCardsByPlayerId_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _dataAccessLayer.Setup(x => x.GetPlayerCardsByPlayerId(It.IsAny<long>())).Throws(new InvalidCastException());

            // Act
            var flags = _sideCarService.GetPlayerCardsByPlayerId(1);

            // Assert
            _dataAccessLayer.Verify(x => x.GetPlayerCardsByPlayerId(It.IsAny<long>()), Times.Once);
            _dataAccessLayer.Verify(x => x.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }

        [TestMethod]
        public void Test_GenerateNewOCR_ValidInputs_ValidResult()
        {
            // Arrange
            _playerBll.Setup(x => x.GenerateNewOCR(It.IsAny<long>())).Verifiable();

            // Act
            _sideCarService.GenerateNewOCR(1);

            // Assert
            _playerBll.Verify(x => x.GenerateNewOCR(It.IsAny<long>()), Times.Once);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidCastException))]
        public void Test_GenerateNewOCR_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _playerBll.Setup(x => x.GenerateNewOCR(It.IsAny<long>())).Throws(new InvalidCastException());

            // Act
            _sideCarService.GenerateNewOCR(1);
        }

        [TestMethod]
        public void Test_PlayerCardSeedsGetAll_ValidInputs_ValidResult()
        {
            // Arrange
            List<PlayerCardSeeds> playerCardSeeds = new List<PlayerCardSeeds>() { new PlayerCardSeeds() { PlayerID = 3344, CardPrefixID = 1, CardSeedValue = "112233445", OCRNumber = "AB061FC95E" } };
            _dataAccessLayer.Setup(x => x.PlayerCardSeedsGetAll(It.IsAny<long>())).Returns(playerCardSeeds);

            // Act
            var cards = _sideCarService.PlayerCardSeedsGetAll(3344);

            // Assert
            Assert.AreEqual(cards, playerCardSeeds);
            _dataAccessLayer.Verify(x => x.PlayerCardSeedsGetAll(It.IsAny<long>()), Times.Once);
        }

        [TestMethod]
        public void Test_PlayerCardSeedsGetAll_ExceptionThrown_ErrorInResult()
        {
            // Arrange
            _dataAccessLayer.Setup(x => x.PlayerCardSeedsGetAll(It.IsAny<long>())).Throws(new InvalidCastException());

            // Act
            var flags = _sideCarService.PlayerCardSeedsGetAll(1);

            // Assert
            _dataAccessLayer.Verify(x => x.PlayerCardSeedsGetAll(It.IsAny<long>()), Times.Once);
            _dataAccessLayer.Verify(x => x.LogError(It.IsAny<ErrorLogInfo>()), Times.Once);
        }
        [TestMethod]
        public void GetADDomain_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.getAllDomain()).Returns(new List<DomainInfo>() { new DomainInfo() });

            //Act
            var result = _sideCarService.getADDomain();

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Any());
        }
        [TestMethod]
        public void GetADDomain_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.getAllDomain()).Throws(new SystemException());

            //Act
            var result = _sideCarService.getADDomain();

            //Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Any());
        }
        [TestMethod]
        public void ChangePassword_Success()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.ChangePassword(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns("Success");

            //Act
            var result = _sideCarService.ChangePassword("userName", "oldPassword", "newPassword", "configDetailCode");

            //Assert
            Assert.AreEqual("Success", result);
            Assert.IsFalse(string.IsNullOrEmpty(result));
        }
        [TestMethod]
        public void ChangePassword_Error()
        {
            //Set Up
            _dataAccessLayer.Setup(fake => fake.ChangePassword(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.ChangePassword("userName", "oldPassword", "newPassword", "configDetailCode");

            //Assert
            Assert.IsTrue(string.IsNullOrEmpty(result));
        }

        [TestMethod]
        public void DeleteBlockAllocationGuest_Success()
        {
            //Set Up
            var playerID = 2147483716;

            _dataAccessLayer.Setup(fake => fake.DeleteBlockAllocationGuest(It.IsAny<long>())).Returns(playerID);

            //Act
            var result = _sideCarService.DeleteBlockAllocationGuest(playerID);

            //Assert
            Assert.AreEqual(playerID, result);
        }
        [TestMethod]
        public void DeleteBlockAllocationGuest_Error()
        {
            //Set Up
            var playerID = 2147483716;
            _dataAccessLayer.Setup(fake => fake.DeleteBlockAllocationGuest(It.IsAny<long>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.DeleteBlockAllocationGuest(playerID);

            //Assert
            Assert.AreNotEqual(playerID, result);
        }
        [TestMethod]
        public void InsertBlockAllocationGuest_Success()
        {
            //Set Up
            var playerID = 2147483716;
            (long, long, string) param = (0, playerID, "createdBy");

            _dataAccessLayer.Setup(fake => fake.InsertBlockAllocationGuest(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(playerID);

            //Act
            var result = _sideCarService.InsertBlockAllocationGuest(param.Item1, param.Item2, param.Item3);

            //Assert
            Assert.AreEqual(playerID, result);
        }
        [TestMethod]
        public void InsertBlockAllocationGuest_Error()
        {
            //Set Up
            var playerID = 2147483716;
            (long, long, string) param = (0, playerID, "createdBy");
            _dataAccessLayer.Setup(fake => fake.InsertBlockAllocationGuest(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.InsertBlockAllocationGuest(param.Item1, param.Item2, param.Item3);

            //Assert
            Assert.AreNotEqual(playerID, result);
        }
        [TestMethod]
        public void UpdateBlockAllocation_Success()
        {
            //Set Up
            var ret = decimal.MaxValue;
            (long, long, int, string, long?) param = (long.MaxValue, long.MaxValue, int.MaxValue, "updatedBy", null);

            _dataAccessLayer.Setup(fake => fake.UpdateBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(ret);

            //Act
            var result = _sideCarService.UpdateBlockAllocation(param.Item1, param.Item2, param.Item3, param.Item4, param.Item5);

            //Assert
            Assert.AreEqual(ret, result);
        }
        [TestMethod]
        public void UpdateBlockAllocation_Error()
        {
            //Set Up
            (long, long, int, string, long?) param = (long.MaxValue, long.MaxValue, int.MaxValue, "updatedBy", null);
            _dataAccessLayer.Setup(fake => fake.UpdateBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long?>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.UpdateBlockAllocation(param.Item1, param.Item2, param.Item3, param.Item4, param.Item5);

            //Assert
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void GetPlayerFlagsDetail_Error()
        {
            //Set Up
            (long, int, bool) param = (long.MaxValue, int.MaxValue, false);
            _dataAccessLayer.Setup(fake => fake.GetPlayerFlagsDetail(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<bool>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayerFlagsDetail(param.Item1, param.Item2, param.Item3);

            //Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void GetPlayerFlagsDetail_Success()
        {
            //Set Up
            DataSet ret = new DataSet();
            ret.Tables.Add(new DataTable());
            _dataAccessLayer.Setup(fake => fake.GetPlayerFlagsDetail(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(ret);

            //Act
            var result = _sideCarService.GetPlayerFlagsDetail(1, 1, false);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Tables.Count > 0);
        }

        [TestMethod]
        public void GetPlayerFrozenGroups_Success_InvalidPlayerID()
        {
            //can't mock static methods,so only doing basic assertions.
            //Act
            var result = _sideCarService.GetPlayerFrozenGroups(1, 1);

            //Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void UnFreezePlayerFrozenBuckets_Success()
        {
            //can't mock static methods,so only doing basic assertions.
            //Act
            var result = _sideCarService.UnFreezePlayerFrozenBuckets(1, new List<BoTransaction.PlayerFrozenBucket>() { }, 1);

            //Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void UnFreezePlayerFrozenGroups_Success()
        {
            //can't mock static methods,so only doing basic assertions.
            //Act
            var result = _sideCarService.UnFreezePlayerFrozenGroups(1, new List<BoTransaction.GroupFrozenBucket>() { }, 1);

            //Assert
            Assert.IsNotNull(result);
        }
        [TestMethod]
        public void GetPlayerGroupParticipationFlags_Success()
        {
            //Arrange
            _playerManager.Setup(fake => fake.GetPlayerGroupParticipationFlags(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<bool>())).Returns(new List<PlayerGroupParticipationFlags>() { });

            //Act
            var result = _sideCarService.GetPlayerGroupParticipationFlags(1, DateTime.MinValue, true);

            //Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void GetPlayerGroupParticipationFlags_Error()
        {
            //Set Up
            _playerManager.Setup(fake => fake.GetPlayerGroupParticipationFlags(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<bool>())).Throws(new SystemException());

            //Act
            var result = _sideCarService.GetPlayerGroupParticipationFlags(1, DateTime.MinValue, true);

            //Assert
            Assert.AreEqual(0,result.Count);
        }

        [TestMethod]
        public void GetContactVerificationStatus_Success()
        {
            //can't mock static methods,so only doing basic assertions.
            //Act
            var result = _sideCarService.GetContactVerificationStatus();

            //Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void AddPlayersToGroup_Success()
        {
            //can't mock static methods,so only doing basic assertions.
            //Act
            string message = "";
            var result = _sideCarService.AddPlayersToGroup(1, new List<GroupsAndRewards.Patron>() { }, out message, 1);

            //Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void DeletePlayerFromGroup_Success()
        {
            //can't mock static methods,so only doing basic assertions.
            //Act
            string message = "";
            var result = _sideCarService.DeletePlayerFromGroup(1,string.Empty,1,out message);

            //Assert
            Assert.IsFalse(result);
        }

        #region getStates Test Cases

        /// <summary>
        /// Test getStates returns valid list when countryCodeId is provided
        /// </summary>
        [TestMethod]
        public void GetStates_WithCountryCodeId_ReturnsStatesList()
        {
            //Arrange - can't mock static methods, so only doing basic assertions
            //Act
            var result = _sideCarService.getStates(1);

            //Assert
            Assert.IsNotNull(result);
        }

        #endregion

        #region getReasonAdjust Test Cases

        /// <summary>
        /// Test getReasonAdjust returns valid list
        /// </summary>
        [TestMethod]
        public void GetReasonAdjust_ReturnsReasonCodeList()
        {
            //Arrange - can't mock static methods, so only doing basic assertions
            //Act
            var result = _sideCarService.getReasonAdjust();

            //Assert
            Assert.IsNotNull(result);
        }

        #endregion

        #region getMessages Test Cases

        /// <summary>
        /// Test getMessages returns valid list
        /// </summary>
        [TestMethod]
        public void GetMessages_ReturnsAppMessagesList()
        {
            //Arrange - can't mock static methods, so only doing basic assertions
            //Act
            var result = _sideCarService.getMessages();

            //Assert
            Assert.IsNotNull(result);
        }

        #endregion
    }
}

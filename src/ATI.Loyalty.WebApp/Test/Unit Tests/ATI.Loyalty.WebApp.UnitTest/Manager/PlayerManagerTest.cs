using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Runtime.Serialization;
using System.Data.SqlClient;
using ATI.Loyalty.Common.Data;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// Class PlayerManagerTest.
    /// </summary>
    [TestClass]
    public class PlayerManagerTest
    {
        #region Local Constants
        /// <summary>
        /// The one
        /// </summary>
        private const long ONE = 1;
        /// <summary>
        /// The zero
        /// </summary>
        private const long ZERO = 1;
        /// <summary>
        /// The moq
        /// </summary>
        private const string MOQ = "Moq";
        /// <summary>
        /// The system exception
        /// </summary>
        private const string SYSTEM_EXCEPTION = "System.Exception";
        /// <summary>
        /// The player id1
        /// </summary>
        private const string PlayerId1 = "S2000000001";
        /// <summary>
        /// The player id2
        /// </summary>
        private const string PlayerId2 = "S2000000002";
        /// <summary>
        /// The player id3
        /// </summary>
        private const string PlayerId3 = "S2000000003";
        /// <summary>
        /// The yes
        /// </summary>
        private const string Yes = "Y";
        /// <summary>
        /// The no
        /// </summary>
        private const string No = "N";
        /// <summary>
        /// The file data format
        /// </summary>
        private const string fileDataFormat = "{0},{1},{2}";
        /// <summary>
        /// The incorrect value
        /// </summary>
        private const string IncorrectValue = "TestIncorrect";
        /// <summary>
        /// The column1
        /// </summary>
        private const string Column1 = "A";
        /// <summary>
        /// The column2
        /// </summary>
        private const string Column2 = "B";
        /// <summary>
        /// The column3
        /// </summary>
        private const string Column3 = "C";
        #endregion

        #region Private Fields
        /// <summary>
        /// The player dal
        /// </summary>
        private static Mock<IPlayerDAL> playerDAL;
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<IPlayerDAL> _dbop = null;
        private Mock<IBalanceDAL> _balanceDal = null;

        /// <summary>
        /// The expiration rule test manager
        /// </summary>
        private PlayerManager _playerManager = null;
        /// <summary>
        /// The target to test
        /// </summary>
        private static PlayerManager targetToTest;
        /// <summary>
        /// The file data
        /// </summary>
        private List<string> fileData;
        /// <summary>
        /// The failed to upload
        /// </summary>
        private List<PlayerInfo> failedToUpload;
        /// <summary>
        /// The result associated players
        /// </summary>
        List<PlayerInfo> resultAssociatedPlayers;
        #endregion

        #region Initializers

        /// <summary>
        /// Players the manager test initializer.
        /// </summary>
        /// <param name="context">The context.</param>
        [ClassInitialize]
        public static void PlayerManagerTestInitializer(TestContext context)
        {
            playerDAL = new Mock<IPlayerDAL>();
            targetToTest = new PlayerManager(playerDAL.Object);
        }

        /// <summary>
        /// Players the manager initializer.
        /// </summary>
        [TestInitialize]
        public void PlayerManagerInitializer()
        {
            this.fileData = new List<string>();
            this.failedToUpload = new List<PlayerInfo>();
            this.resultAssociatedPlayers = new List<PlayerInfo>();
            _dbop = new Mock<IPlayerDAL>();
            _balanceDal = new Mock<IBalanceDAL>();
            _playerManager = new PlayerManager(_dbop.Object, _balanceDal.Object);
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dbop = null;
            _playerManager = null;
        }
        #endregion

        #region Private Methods

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="isEarner">if set to <c>true</c> [is earner].</param>
        /// <param name="isRedeemer">if set to <c>true</c> [is redeemer].</param>
        /// <param name="isActive">if set to <c>true</c> [is active].</param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="onlyUniversalPlayerId">if set to <c>true</c> [only universal player identifier].</param>
        /// <returns>PlayerInfo.</returns>
        private PlayerInfo GetPlayerInfo(string universalPlayerId, bool isEarner, bool isRedeemer, bool isActive, bool active, bool onlyUniversalPlayerId = false)
        {
            PlayerInfo infoP = new PlayerInfo() { UniversalPlayerId = universalPlayerId };
            if (!onlyUniversalPlayerId)
            {
                infoP.IsEarner = isEarner;
                infoP.IsRedeemer = isRedeemer;
                infoP.Active = active;
                infoP.IsActive = isActive;
            }

            return infoP;
        }

        #endregion

        #region Test Cases


        /// <summary>
        /// Executes the adjust bucket balance success.
        /// </summary>
        [TestMethod]
        public void Execute_AdjustBucketBalance_Success()
        {
            //TimeZoneHelper is not testable for now, will fix it later.
            //Arrange
            //_balanceDal.Setup(fake => fake.AdjustBucketBalance(It.IsAny<BucketAdjustment>())).Returns(ONE);

            ////Act
            //long bucketBalanceId = _playerManager.AdjustBucketBalance(ONE, ONE, ONE, string.Empty, string.Empty, true, DateTime.Now);

            ////Assert
            //Assert.AreEqual(ONE, bucketBalanceId);
        }

        /// <summary>
        /// Executes the adjust bucket balance error.
        /// </summary>
        [TestMethod]
        public void Execute_AdjustBucketBalance_Error()
        {
            //TimeZoneHelper is not testable for now, will fix it later.
            //Arrange
            //long bucketBalanceId = ZERO;
            //_balanceDal.Setup(fake => fake.AdjustBucketBalance(It.IsAny<BucketAdjustment>())).Throws(new Exception { });

            //try
            //{
            //    //Act
            //    bucketBalanceId = _playerManager.AdjustBucketBalance(ONE, ONE, ONE, string.Empty, string.Empty, true, DateTime.Now);
            //}
            //catch (Exception ex)
            //{
            //    //Assert
            //    Assert.AreEqual(ZERO, bucketBalanceId);
            //    Assert.AreEqual(MOQ, ex.Source);
            //    Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            //}
        }


        /// <summary>
        /// Executes the is temporary player success.
        /// </summary>
        [TestMethod]
        public void Execute_IsTempPlayer_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.IsTempPlayer(It.IsAny<long>())).Returns(true);

            //Act
            bool isTempPlayer = _playerManager.IsTempPlayer(ONE);

            //Assert
            Assert.AreEqual(true, isTempPlayer);
        }

        /// <summary>
        /// Executes the is temporary player error.
        /// </summary>
        [TestMethod]
        public void Execute_IsTempPlayer_Error()
        {
            //Arrange
            bool isTempPlayer = false;
            _dbop.Setup(fake => fake.IsTempPlayer(It.IsAny<long>())).Throws(new Exception { });

            try
            {
                //Act
                isTempPlayer = _playerManager.IsTempPlayer(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, isTempPlayer);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the player donot contact success.
        /// </summary>
        [TestMethod]
        public void Execute_PlayerDonotContact_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.PlayerDonotContact(It.IsAny<long>())).Returns(true);

            //Act
            bool doNotContact = _playerManager.PlayerDonotContact(ONE);

            //Assert
            Assert.AreEqual(true, doNotContact);
        }

        /// <summary>
        /// Executes the is temporary player error.
        /// </summary>
        [TestMethod]
        public void Execute_PlayerDonotContact_Error()
        {
            //Arrange
            bool doNotContact = false;
            _dbop.Setup(fake => fake.PlayerDonotContact(It.IsAny<long>())).Throws(new Exception { });

            try
            {
                //Act
                doNotContact = _playerManager.PlayerDonotContact(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, doNotContact);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the player deceased success.
        /// </summary>
        [TestMethod]
        public void Execute_PlayerDeceased_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.PlayerDeceased(It.IsAny<long>())).Returns(true);

            //Act
            bool isPlayerDeceased = _playerManager.PlayerDeceased(ONE);

            //Assert
            Assert.AreEqual(true, isPlayerDeceased);
        }

        /// <summary>
        /// Executes the is temporary player error.
        /// </summary>
        [TestMethod]
        public void Execute_PlayerDeceased_Error()
        {
            //Arrange
            bool isPlayerDeceased = false;
            _dbop.Setup(fake => fake.PlayerDeceased(It.IsAny<long>())).Throws(new Exception { });

            try
            {
                //Act
                isPlayerDeceased = _playerManager.PlayerDeceased(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, isPlayerDeceased);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the has scheduled tours success.
        /// </summary>
        [TestMethod]
        public void Execute_HasScheduledTours_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.HasScheduledTours(It.IsAny<long>())).Returns(true);

            //Act
            bool hasScheduledTours = _playerManager.HasScheduledTours(ONE);

            //Assert
            Assert.AreEqual(true, hasScheduledTours);
        }

        /// <summary>
        /// Executes the is temporary player error.
        /// </summary>
        [TestMethod]
        public void Execute_HasScheduledTours_Error()
        {
            //Arrange
            bool hasScheduledTours = false;
            _dbop.Setup(fake => fake.HasScheduledTours(It.IsAny<long>())).Throws(new Exception { });

            try
            {
                //Act
                hasScheduledTours = _playerManager.HasScheduledTours(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, hasScheduledTours);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the is advance booking available success.
        /// </summary>
        [TestMethod]
        public void Execute_IsAdvanceBookingAvailable_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetPlayerHotel_IsAdvanceBookingAvailable(It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool advanceBookingAvailable = _playerManager.IsAdvanceBookingAvailable(ONE, ONE);

            //Assert
            Assert.AreEqual(true, advanceBookingAvailable);
        }

        /// <summary>
        /// Executes the is temporary player error.
        /// </summary>
        [TestMethod]
        public void Execute_IsAdvanceBookingAvailable_Error()
        {
            //Arrange
            bool advanceBookingAvailable = false;
            _dbop.Setup(fake => fake.GetPlayerHotel_IsAdvanceBookingAvailable(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });

            try
            {
                //Act
                advanceBookingAvailable = _playerManager.IsAdvanceBookingAvailable(ONE, ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, advanceBookingAvailable);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the player bad profile details success.
        /// </summary>
        [TestMethod]
        public void Execute_PlayerBadProfileDetails_Success()
        {
            //Arrange
            DataTable badProfile = new DataTable();
            badProfile.Columns.Add("BadAddress", typeof(bool));
            badProfile.Columns.Add("BadEmail", typeof(bool));
            badProfile.Columns.Add("BadPhone", typeof(bool));
            badProfile.Columns.Add("BadSMS", typeof(bool));
            badProfile.Columns.Add("BadSocial", typeof(bool));

            badProfile.Rows.Add(1, 0, 1, 1, 1);

            DataSet badProfileDetails = new DataSet();
            badProfileDetails.Tables.Add(badProfile);

            _dbop.Setup(fake => fake.PlayerBadProfileDetails(It.IsAny<long>())).Returns(badProfileDetails);

            //Act
            DataSet result = _playerManager.PlayerBadProfileDetails(ONE);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            Assert.AreEqual(1, result.Tables[0].Rows.Count);
            Assert.AreEqual(true, result.Tables[0].Rows[0][0]);
            Assert.AreEqual(false, result.Tables[0].Rows[0][1]);
        }

        /// <summary>
        /// Executes the player bad profile details error.
        /// </summary>
        [TestMethod]
        public void Execute_PlayerBadProfileDetails_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.PlayerBadProfileDetails(It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                _playerManager.PlayerBadProfileDetails(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the is player in house success.
        /// </summary>
        [TestMethod]
        public void Execute_IsPlayerInHouse_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetPlayerHotel_IsPlayerInHouse(It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool result = _playerManager.IsPlayerInHouse(ONE, ONE);

            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the is player in house error.
        /// </summary>
        [TestMethod]
        public void Execute_IsPlayerInHouse_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.GetPlayerHotel_IsPlayerInHouse(It.IsAny<long>(), It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                _playerManager.IsPlayerInHouse(ONE, ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the get player flag ld details success.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerFlagLDDetails_Success()
        {
            //Arrange
            DataTable flagDetails = new DataTable();
            flagDetails.Columns.Add("FullName", typeof(string));
            flagDetails.Columns.Add("Arrival", typeof(DateTime));
            flagDetails.Columns.Add("Departure", typeof(DateTime));
            flagDetails.Columns.Add("ReservationID", typeof(string));

            flagDetails.Rows.Add("Peter Pan", DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1), "121156");

            DataSet playerFlagDetails = new DataSet();
            playerFlagDetails.Tables.Add(flagDetails);

            _dbop.Setup(fake => fake.GetPlayerFlagLDDetails(It.IsAny<long>(), It.IsAny<long>())).Returns(playerFlagDetails);

            //Act
            DataSet result = _playerManager.GetPlayerFlagLDDetails(ONE, ONE);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            Assert.AreEqual(1, result.Tables[0].Rows.Count);
            Assert.AreEqual("Peter Pan", result.Tables[0].Rows[0][0]);
            Assert.AreEqual("121156", result.Tables[0].Rows[0][3]);
        }

        /// <summary>
        /// Executes the get player flag ld details error.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerFlagLDDetails_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.GetPlayerFlagLDDetails(It.IsAny<long>(), It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                _playerManager.GetPlayerFlagLDDetails(ONE, ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the get player flag participant type details success.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerFlagParticipantTypeDetails_Success()
        {
            //Arrange
            CorporateRewardInfo info = new CorporateRewardInfo()
            {
                CorporateRewardID = 1,
                Name = "AIDC Systems",
                AssociatedPlayers = new List<PlayerInfo>()
                {
                    new PlayerInfo
                    {
                        IsRedeemer = true,
                        IsEarner = false
                    }
                }
            };

            _dbop.Setup(fake => fake.GetPlayerFlagParticipantTypeDetails(It.IsAny<long>(), It.IsAny<long>())).Returns(info);

            //Act
            CorporateRewardInfo result = _playerManager.GetPlayerFlagParticipantTypeDetails(ONE, ONE);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.AssociatedPlayers.Count);
            Assert.AreEqual("AIDC Systems", result.Name);
            Assert.AreEqual(1, result.CorporateRewardID);
        }

        /// <summary>
        /// Executes the get player flag participant type details error.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerFlagParticipantTypeDetails_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.GetPlayerFlagParticipantTypeDetails(It.IsAny<long>(), It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                _playerManager.GetPlayerFlagParticipantTypeDetails(ONE, ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the is player logged in hotel success.
        /// </summary>
        [TestMethod]
        public void Execute_IsPlayerLoggedInHotel_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetPlayerHotel_IsLoggedIN(It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool result = _playerManager.IsPlayerLoggedInHotel(ONE, ONE);

            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the is player logged in hotel error.
        /// </summary>
        [TestMethod]
        public void Execute_IsPlayerLoggedInHotel_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.GetPlayerHotel_IsLoggedIN(It.IsAny<long>(), It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                _playerManager.IsPlayerLoggedInHotel(ONE, ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the get universal player identifier by card number success.
        /// </summary>
        [TestMethod]
        public void Execute_GetUniversalPlayerIDByCardNumber_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetUniversalPlayerIDByCardNumber(It.IsAny<string>())).Returns("A7000000001");

            //Act
            string result = _playerManager.GetUniversalPlayerIDByCardNumber("123465789");

            //Assert
            Assert.AreEqual("A7000000001", result);
        }

        /// <summary>
        /// Executes the get universal player identifier by card number error.
        /// </summary>
        [TestMethod]
        public void Execute_GetUniversalPlayerIDByCardNumber_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.GetUniversalPlayerIDByCardNumber(It.IsAny<string>())).Throws(exception);

            try
            {
                //Act
                _playerManager.GetUniversalPlayerIDByCardNumber("123465789");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the get non adjust player tier success.
        /// </summary>
        [TestMethod]
        public void Execute_GetNonAdjustPlayerTier_Success()
        {
            //Arrange
            DataTable tierDetails = new DataTable();
            tierDetails.Columns.Add("TierName", typeof(string));
            tierDetails.Columns.Add("TierID", typeof(int));

            tierDetails.Rows.Add("Gold", 1);
            tierDetails.Rows.Add("Silver", 2);
            tierDetails.Rows.Add("Platinum", 3);

            DataSet playerTierDetails = new DataSet();
            playerTierDetails.Tables.Add(tierDetails);

            _dbop.Setup(fake => fake.GetNonAdjustPlayerTier(It.IsAny<long>())).Returns(playerTierDetails);

            //Act
            var result = _playerManager.GetNonAdjustPlayerTier(ONE);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            Assert.AreEqual(3, result.Tables[0].Rows.Count);
            Assert.AreEqual("Gold", result.Tables[0].Rows[0][0]);
            Assert.AreEqual(1, result.Tables[0].Rows[0][1]);
            Assert.AreEqual("Platinum", result.Tables[0].Rows[2][0]);
            Assert.AreEqual(3, result.Tables[0].Rows[2][1]);
        }

        /// <summary>
        /// Executes the get non adjust player tier error.
        /// </summary>
        [TestMethod]
        public void Execute_GetNonAdjustPlayerTier_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.GetNonAdjustPlayerTier(It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                _playerManager.GetNonAdjustPlayerTier(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the get synchronize property played success.
        /// </summary>
        [TestMethod]
        public void Execute_GetSyncPropertyPlayed_Success()
        {
            //Arrange
            DataTable propertyDetails = new DataTable();
            propertyDetails.Columns.Add("PropertyId", typeof(int));
            propertyDetails.Rows.Add(10);

            DataSet playerPropertyDetails = new DataSet();
            playerPropertyDetails.Tables.Add(propertyDetails);

            _dbop.Setup(fake => fake.GetSyncPropertyPlayed(It.IsAny<long>())).Returns(playerPropertyDetails);

            //Act
            var result = _playerManager.GetSyncPropertyPlayed(ONE);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            Assert.AreEqual(1, result.Tables[0].Rows.Count);
            Assert.AreEqual(10, result.Tables[0].Rows[0][0]);
        }

        /// <summary>
        /// Executes the get synchronize property played error.
        /// </summary>
        [TestMethod]
        public void Execute_GetSyncPropertyPlayed_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.GetSyncPropertyPlayed(It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                _playerManager.GetSyncPropertyPlayed(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }
        /// <summary>
        /// Executes the get synchronize property by property identifier list success.
        /// </summary>
        [TestMethod]
        public void Execute_GetSyncPropertyByPropertyIdList_Success()
        {
            //Arrange
            DataTable propertyDetails = new DataTable();
            propertyDetails.Columns.Add("PropertyId", typeof(int));
            propertyDetails.Columns.Add("PropertyName", typeof(string));
            propertyDetails.Rows.Add(1, "Property 1");
            propertyDetails.Rows.Add(2, "Property 2");

            DataSet playerPropertyDetails = new DataSet();
            playerPropertyDetails.Tables.Add(propertyDetails);

            _dbop.Setup(fake => fake.GetSyncPropertyByPropertyIdList(It.IsAny<string>())).Returns(playerPropertyDetails);

            //Act
            var result = _playerManager.GetSyncPropertyByPropertyIdList("1, 2");

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            Assert.AreEqual(2, result.Tables[0].Rows.Count);
            Assert.AreEqual(1, result.Tables[0].Rows[0][0]);
            Assert.AreEqual("Property 1", result.Tables[0].Rows[0][1]);
            Assert.AreEqual(2, result.Tables[0].Rows[1][0]);
            Assert.AreEqual("Property 2", result.Tables[0].Rows[1][1]);
        }

        /// <summary>
        /// Executes the get synchronize property by property identifier list error.
        /// </summary>
        [TestMethod]
        public void Execute_GetSyncPropertyByPropertyIdList_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.GetSyncPropertyByPropertyIdList(It.IsAny<string>())).Throws(exception);

            try
            {
                //Act
                _playerManager.GetSyncPropertyByPropertyIdList("1, 2");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the adjust tier success.
        /// </summary>
        [TestMethod]
        public void Execute_AdjustTier_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.AdjustTier(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(1);

            //Act
            long result = _playerManager.AdjustTier("A7000000001", 100, "oladmin", "A7", "oladmin", null);

            //Assert
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes the adjust tier error.
        /// </summary>
        [TestMethod]
        public void Execute_AdjustTier_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.AdjustTier(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(exception);

            try
            {
                //Act
                _playerManager.AdjustTier("A7000000001", 100, "oladmin", "A7", "oladmin", null);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the get address type success.
        /// </summary>
        [TestMethod]
        public void Execute_GetAddressType_Success()
        {
            //Arrange
            DataTable addressDetails = new DataTable();
            addressDetails.Columns.Add("AddressTypeID", typeof(long));
            addressDetails.Columns.Add("PropertyID", typeof(long));
            addressDetails.Columns.Add("AddressType", typeof(string));
            addressDetails.Columns.Add("AddressTypeDesc", typeof(string));
            addressDetails.Columns.Add("Active", typeof(bool));
            addressDetails.Columns.Add("CreatedDate", typeof(DateTime));
            addressDetails.Columns.Add("CreatedBy", typeof(string));
            addressDetails.Columns.Add("UpdatedDate", typeof(DateTime));
            addressDetails.Columns.Add("UpdatedBy", typeof(string));

            addressDetails.Rows.Add(1, 1, "Mail", "Mail", 1, DateTime.Now, "System", DateTime.Now, "System");
            addressDetails.Rows.Add(1, 2, "Residence", "Residence", 1, DateTime.Now, "System", DateTime.Now, "System");

            DataSet playerAddressDetails = new DataSet();
            playerAddressDetails.Tables.Add(addressDetails);

            _dbop.Setup(fake => fake.GetAddressType(It.IsAny<long>())).Returns(playerAddressDetails);

            //Act
            var result = _playerManager.GetAddressType(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1L, result.Tables.Count);
            Assert.AreEqual(2L, result.Tables[0].Rows.Count);
            Assert.AreEqual(1L, result.Tables[0].Rows[0][0]);
            Assert.AreEqual("Mail", result.Tables[0].Rows[0][2]);
            Assert.AreEqual(2L, result.Tables[0].Rows[1][1]);
            Assert.AreEqual("Residence", result.Tables[0].Rows[1][2]);
        }

        /// <summary>
        /// Executes the get address type error.
        /// </summary>
        [TestMethod]
        public void Execute_GetAddressType_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.GetAddressType(It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                var result = _playerManager.GetAddressType(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the enroll player property success.
        /// </summary>
        [TestMethod]
        public void Execute_EnrollPlayerProperty_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.EnrollPlayerProperty(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>())).Returns(999);

            //Act
            int result = _playerManager.EnrollPlayerProperty("A7000000001", 1, "oladmin");

            //Assert
            Assert.AreEqual(999, result);
        }

        /// <summary>
        /// Executes the enroll player property error.
        /// </summary>
        [TestMethod]
        public void Execute_EnrollPlayerProperty_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.EnrollPlayerProperty(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>())).Throws(exception);

            try
            {
                //Act
                var result = _playerManager.EnrollPlayerProperty("A7000000001", 1, "oladmin");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the synchronize player success.
        /// </summary>
        [TestMethod]
        public void Execute_SyncPlayer_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.SyncPlayer(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(new DataSet());

            //Act
            DataSet result = _playerManager.SyncPlayer("A7000000001", "oladmin",0);

            //Assert
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Executes the synchronize player error.
        /// </summary>
        [TestMethod]
        public void Execute_SyncPlayer_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.SyncPlayer(It.IsAny<string>(), It.IsAny<string>(),It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                DataSet result = _playerManager.SyncPlayer("A7000000001", "oladmin",0);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// Executes the adjust player tier success.
        /// </summary>
        [TestMethod]
        public void Execute_AdjustPlayerTier_Success()
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("Result", typeof(int));
            dt.Rows.Add(200);
            ds.Tables.Add(dt);
            //Arrange
            _dbop.Setup(fake => fake.AdjustPlayerTier(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ds);

            //Act
            DataSet result = _playerManager.AdjustPlayerTier(0, 1, 2, 2, DateTime.Now, "oladmin", null, "oladmin", "oladmin",null);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(200, Convert.ToInt64(result.Tables[0].Rows[0][0]));
        }

        /// <summary>
        /// Executes the adjust player tier error.
        /// </summary>
        [TestMethod]
        public void Execute_AdjustPlayerTier_Error()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dbop.Setup(fake => fake.AdjustPlayerTier(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(),It.IsAny<string>())).Throws(exception);

            try
            {
                //Act
                DataSet result = _playerManager.AdjustPlayerTier(0, 1, 2, 2, DateTime.Now, "oladmin", null, "oladmin", "oladmin", null);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }



        /// <summary>
        /// Tests the get player corporate reward information when file data is correct then corporate reward information populated with associated players.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_WhenFileDataIsCorrect_ThenCorporateRewardInfoPopulatedWithAssociatedPlayers()
        {
            // Arrange
            this.fileData.Add(string.Format(fileDataFormat, Column1, Column2, Column3));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId1, Yes, Yes));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId2, Yes, No));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId3, Yes, Yes));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId1, true, true, true, true));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId2, true, false, true, true));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId3, true, false, true, true));
            playerDAL.Setup(x => x.GetAssociatedPlayers(It.IsAny<List<PlayerInfo>>(), It.IsAny<List<PlayerInfo>>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(this.resultAssociatedPlayers);

            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.IsFalse(actualResult.AssociatedPlayers.IsNullOrEmpty<PlayerInfo>());
            Assert.AreEqual(3, actualResult.AssociatedPlayers.Count);
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[0]));
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[1]));
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[2]));
            Assert.IsNotNull(actualResult.AssociatedProperties);
            Assert.AreEqual(0, actualResult.AssociatedProperties.Count);
            Assert.IsFalse(this.failedToUpload.Any<PlayerInfo>());
        }



        /// <summary>
        /// Tests the get player corporate reward information when file data is null then corporate reward information is null.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_WhenFileDataIsNull_ThenCorporateRewardInfoIsNull()
        {
            // Arrange
            this.fileData = null;

            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNull(actualResult);
            Assert.IsFalse(this.failedToUpload.Any<PlayerInfo>());
        }

        /// <summary>
        /// Tests the get player corporate reward information when file data is not null but empty then corporate reward information is null.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_WhenFileDataIsNotNullButEmpty_ThenCorporateRewardInfoIsNull()
        {
            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNull(actualResult);
            Assert.IsFalse(this.failedToUpload.Any<PlayerInfo>());
        }



        /// <summary>
        /// Tests the get player corporate reward information when file data contains duplicate player identifier then corporate reward information populated with last record of duplicate ones associated players.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_WhenFileDataContainsDuplicatePlayerID_ThenCorporateRewardInfoPopulatedWithLastRecordOfDuplicateOnesAssociatedPlayers()
        {
            // Arrange
            this.fileData.Add(string.Format(fileDataFormat, Column1, Column2, Column3));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId1, Yes, Yes));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId1, Yes, No));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId3, Yes, Yes));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId1, true, false, true, true));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId3, true, true, true, true));
            playerDAL.Setup(x => x.GetAssociatedPlayers(It.IsAny<List<PlayerInfo>>(), It.IsAny<List<PlayerInfo>>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(this.resultAssociatedPlayers);

            try
            {
                //Act
                _playerManager.GetPlayerFlagParticipantTypeDetails(ONE, ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }

            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.IsFalse(actualResult.AssociatedPlayers.IsNullOrEmpty<PlayerInfo>());
            Assert.AreEqual(2, actualResult.AssociatedPlayers.Count);
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[0]));
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[1]));
            Assert.IsNotNull(actualResult.AssociatedProperties);
            Assert.AreEqual(0, actualResult.AssociatedProperties.Count);
            Assert.IsFalse(this.failedToUpload.Any<PlayerInfo>());
        }

        /// <summary>
        /// Tests the get player corporate reward information when file data contains non existing player identifier then failed to upload populated with non existing associated players.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_WhenFileDataContainsNonExistingPlayerID_ThenFailedToUploadPopulatedWithNonExistingAssociatedPlayers()
        {
            // Arrange
            this.fileData.Add(string.Format(fileDataFormat, Column1, Column2, Column3));
            this.fileData.Add(string.Format(fileDataFormat, IncorrectValue, Yes, Yes));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId2, Yes, No));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId3, Yes, Yes));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId2, true, false, true, true));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId3, true, true, true, true));
            playerDAL.Setup(x => x.GetAssociatedPlayers(It.IsAny<List<PlayerInfo>>(), It.IsAny<List<PlayerInfo>>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(this.resultAssociatedPlayers).Callback(() =>
            {
                this.failedToUpload.Add(new PlayerInfo() { UniversalPlayerId = IncorrectValue });
            });

            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.IsFalse(actualResult.AssociatedPlayers.IsNullOrEmpty<PlayerInfo>());
            Assert.AreEqual(2, actualResult.AssociatedPlayers.Count);
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[0]));
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[1]));
            Assert.IsNotNull(actualResult.AssociatedProperties);
            Assert.AreEqual(0, actualResult.AssociatedProperties.Count);
            Assert.IsTrue(this.failedToUpload.Any<PlayerInfo>(x => x.UniversalPlayerId.Equals(IncorrectValue)));
        }



        /// <summary>
        /// Tests the get player corporate reward information when file data contains dap player identifier then failed to upload populated with dap associated players.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_WhenFileDataContainsDAPPlayerID_ThenFailedToUploadPopulatedWithDAPAssociatedPlayers()
        {
            // Arrange
            this.fileData.Add(string.Format(fileDataFormat, Column1, Column2, Column3));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId1, Yes, Yes));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId2, Yes, No));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId3, Yes, Yes));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId2, true, false, true, true));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId3, true, true, true, true));
            playerDAL.Setup(x => x.GetAssociatedPlayers(It.IsAny<List<PlayerInfo>>(), It.IsAny<List<PlayerInfo>>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(this.resultAssociatedPlayers).Callback(() =>
            {
                this.failedToUpload.Add(new PlayerInfo() { UniversalPlayerId = PlayerId1 });
            });

            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.IsFalse(actualResult.AssociatedPlayers.IsNullOrEmpty<PlayerInfo>());
            Assert.AreEqual(2, actualResult.AssociatedPlayers.Count);
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[0]));
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[1]));
            Assert.IsNotNull(actualResult.AssociatedProperties);
            Assert.AreEqual(0, actualResult.AssociatedProperties.Count);
            Assert.IsTrue(this.failedToUpload.Any<PlayerInfo>(x => x.UniversalPlayerId.Equals(PlayerId1)));
        }



        /// <summary>
        /// Tests the get player corporate reward information when file data contains merged player identifier then failed to upload populated with merged associated players.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_WhenFileDataContainsMergedPlayerID_ThenFailedToUploadPopulatedWithMergedAssociatedPlayers()
        {
            // Arrange
            this.fileData.Add(string.Format(fileDataFormat, Column1, Column2, Column3));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId1, Yes, Yes));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId2, Yes, No));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId3, Yes, Yes));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId2, true, false, true, true));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId3, true, true, true, true));
            playerDAL.Setup(x => x.GetAssociatedPlayers(It.IsAny<List<PlayerInfo>>(), It.IsAny<List<PlayerInfo>>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(this.resultAssociatedPlayers).Callback(() =>
            {
                this.failedToUpload.Add(new PlayerInfo() { UniversalPlayerId = PlayerId1 });
            });

            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.IsFalse(actualResult.AssociatedPlayers.IsNullOrEmpty<PlayerInfo>());
            Assert.AreEqual(2, actualResult.AssociatedPlayers.Count);
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[0]));
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[1]));
            Assert.IsNotNull(actualResult.AssociatedProperties);
            Assert.AreEqual(0, actualResult.AssociatedProperties.Count);
            Assert.IsTrue(this.failedToUpload.Any<PlayerInfo>(x => x.UniversalPlayerId.Equals(PlayerId1)));
        }


        /// <summary>
        /// Tests the get player corporate reward information when failed to player list is null then corporate reward information is null.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_WhenFailedToPlayerListIsNull_ThenCorporateRewardInfoIsNull()
        {
            // Arrange
            this.fileData.Add(string.Format(fileDataFormat, Column1, Column2, Column3));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId1, Yes, Yes));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId2, Yes, No));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId3, Yes, Yes));
            this.failedToUpload = null;

            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNull(actualResult);
            Assert.IsNull(this.failedToUpload);
        }


        /// <summary>
        /// Tests the get player corporate reward information failed to player list is empty then corporate reward information populated with associated players.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_FailedToPlayerListIsEmpty_ThenCorporateRewardInfoPopulatedWithAssociatedPlayers()
        {
            // Arrange
            this.fileData.Add(string.Format(fileDataFormat, Column1, Column2, Column3));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId1, Yes, Yes));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId2, Yes, No));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId3, Yes, Yes));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId1, true, true, true, true));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId2, true, false, true, true));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId3, true, true, true, true));
            playerDAL.Setup(x => x.GetAssociatedPlayers(It.IsAny<List<PlayerInfo>>(), It.IsAny<List<PlayerInfo>>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(this.resultAssociatedPlayers);
            
            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.IsFalse(actualResult.AssociatedPlayers.IsNullOrEmpty<PlayerInfo>());
            Assert.AreEqual(3, actualResult.AssociatedPlayers.Count);
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[0]));
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[1]));
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[2]));
            Assert.IsNotNull(actualResult.AssociatedProperties);
            Assert.AreEqual(0, actualResult.AssociatedProperties.Count);
            Assert.IsFalse(this.failedToUpload.Any<PlayerInfo>());
        }

        /// <summary>
        /// Tests the get player corporate reward information failed to player list is populated already then failed to player list populated with failed players.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_FailedToPlayerListIsPopulatedAlready_ThenFailedToPlayerListPopulatedWithFailedPlayers()
        {
            // Arrange
            this.fileData.Add(string.Format(fileDataFormat, Column1, Column2, Column3));
            this.fileData.Add(string.Format(fileDataFormat, IncorrectValue + 1, Yes, Yes));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId2, Yes, No));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId3, Yes, Yes));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId2, true, false, true, true));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId3, true, true, true, true));
            this.failedToUpload.Add(new PlayerInfo() { UniversalPlayerId = IncorrectValue });
            playerDAL.Setup(x => x.GetAssociatedPlayers(It.IsAny<List<PlayerInfo>>(), It.IsAny<List<PlayerInfo>>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(this.resultAssociatedPlayers).Callback(() =>
            {
                this.failedToUpload.Add(new PlayerInfo() { UniversalPlayerId = IncorrectValue + 1 });
            });

            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.IsFalse(actualResult.AssociatedPlayers.IsNullOrEmpty<PlayerInfo>());
            Assert.AreEqual(2, actualResult.AssociatedPlayers.Count);
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[0]));
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[1]));
            Assert.IsNotNull(actualResult.AssociatedProperties);
            Assert.AreEqual(0, actualResult.AssociatedProperties.Count);
            Assert.IsTrue(this.failedToUpload.Any<PlayerInfo>(x => x.UniversalPlayerId.Equals(IncorrectValue)));
            Assert.IsTrue(this.failedToUpload.Any<PlayerInfo>(x => x.UniversalPlayerId.Equals(IncorrectValue + 1)));
        }



        /// <summary>
        /// Tests the get player corporate reward information when file data is does not contain column row then first player not included in populated associated players.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_WhenFileDataIsDoesNotContainColumnRow_ThenFirstPlayerNotIncludedInPopulatedAssociatedPlayers()
        {
            // Arrange
            this.fileData.Add(string.Format(fileDataFormat, PlayerId1, Yes, Yes));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId2, Yes, No));
            this.fileData.Add(string.Format(fileDataFormat, PlayerId3, Yes, Yes));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId2, true, false, true, true));
            this.resultAssociatedPlayers.Add(this.GetPlayerInfo(PlayerId3, true, true, true, true));
            playerDAL.Setup(x => x.GetAssociatedPlayers(It.IsAny<List<PlayerInfo>>(), It.IsAny<List<PlayerInfo>>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(this.resultAssociatedPlayers);

            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.IsFalse(actualResult.AssociatedPlayers.IsNullOrEmpty<PlayerInfo>());
            Assert.AreEqual(2, actualResult.AssociatedPlayers.Count);
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[0]));
            Assert.IsTrue(actualResult.AssociatedPlayers.Contains(this.resultAssociatedPlayers[1]));
            Assert.IsNotNull(actualResult.AssociatedProperties);
            Assert.AreEqual(0, actualResult.AssociatedProperties.Count);
            Assert.IsFalse(this.failedToUpload.Any<PlayerInfo>());
        }



        /// <summary>
        /// Tests the get player corporate reward information when file data is not in CSV format then associated players not populated in corporate reward information.
        /// </summary>
        [TestMethod]
        public void Test_GetPlayerCorporateRewardInfo_WhenFileDataIsNotInCSVFormat_ThenAssociatedPlayersNotPopulatedInCorporateRewardInfo()
        {
            // Arrange
            string nonCSVFormat = "{0} {1} {2}";
            this.fileData.Add(string.Format(nonCSVFormat, Column1, Column2, Column3));
            this.fileData.Add(string.Format(nonCSVFormat, PlayerId1, Yes, Yes));
            this.fileData.Add(string.Format(nonCSVFormat, PlayerId2, Yes, No));
            this.fileData.Add(string.Format(nonCSVFormat, PlayerId3, Yes, Yes));
            playerDAL.Setup(x => x.GetAssociatedPlayers(It.IsAny<List<PlayerInfo>>(), It.IsAny<List<PlayerInfo>>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(this.resultAssociatedPlayers);

            // Act
            CorporateRewardInfo actualResult = targetToTest.GetPlayerCorporateRewardInfo(this.fileData, this.failedToUpload, default(long), default(bool));

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.IsTrue(actualResult.AssociatedPlayers.IsNullOrEmpty<PlayerInfo>());
            Assert.IsNotNull(actualResult.AssociatedProperties);
            Assert.AreEqual(0, actualResult.AssociatedProperties.Count);
            Assert.IsFalse(this.failedToUpload.Any<PlayerInfo>());
        }

        [TestMethod]
        public void Test_AddRemoveDeaceasedFlag_AddDeceased_Success()
        {
            var rnd = new Random();
            _dbop.Setup(fake => fake.ATIOutboundAddDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<DateTime>()));
            _dbop.Setup(fake => fake.BALLYOutboundAddDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<DateTime>()));
            _dbop.Setup(fake => fake.GetOtherPlayerProperties(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<long> { rnd.Next(1, 5) });

            _playerManager.AddRemoveDeaceasedFlag(123, true, "test");
            _dbop.Verify(fake => fake.ATIOutboundAddDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
            _dbop.Verify(fake => fake.BALLYOutboundAddDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
            _dbop.Verify(fake => fake.GetOtherPlayerProperties(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.AtLeast(2));
        }

        [TestMethod]
        public void Test_AddRemoveDeaceasedFlag_RemoveDeceased_Success()
        {
            var rnd = new Random();
            _dbop.Setup(fake => fake.ATIOutboundRemoveDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()));
            _dbop.Setup(fake => fake.BALLYOutboundRemoveDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()));
            _dbop.Setup(fake => fake.GetOtherPlayerProperties(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<long> { rnd.Next(1, 5) });

            _playerManager.AddRemoveDeaceasedFlag(123, false, "test");
            _dbop.Verify(fake => fake.ATIOutboundRemoveDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
            _dbop.Verify(fake => fake.BALLYOutboundRemoveDeceasedMessage(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
            _dbop.Verify(fake => fake.GetOtherPlayerProperties(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.AtLeast(2));
        }
        [TestMethod]
        [ExpectedException(typeof(SqlException))]
        public void Test_AddRemoveDeaceasedFlag_AddDeceased_Error()
        {
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            var rnd = new Random();
            _dbop.Setup(fake => fake.GetOtherPlayerProperties(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Throws(exception);
            _playerManager.AddRemoveDeaceasedFlag(123, true, "test");
        }
        #endregion
    }
}


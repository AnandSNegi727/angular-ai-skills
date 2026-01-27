using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// Class CorporateRewardManagerTest.
    /// </summary>
    [TestClass]
    public class CorporateRewardManagerTest
    {
        #region Local Constants
        /// <summary>
        /// The player id1
        /// </summary>
        private const string PlayerId1 = "S2000000001";
        #endregion

        #region Private Fields
        /// <summary>
        /// The corporate reward dal
        /// </summary>
        private static Mock<ICorporateRewardsDAL> corporateRewardDAL;
        /// <summary>
        /// The target to test
        /// </summary>
        private static CorporateRewardManager targetToTest;
        private const string EXCEPTION_NAME = "System.Exception";
        private const string SOURCE = "Moq";
        #endregion

        #region Initializers

        /// <summary>
        /// Players the manager test initializer.
        /// </summary>
        /// <param name="context">The context.</param>
        [ClassInitialize]
        public static void PlayerManagerTestInitializer(TestContext context)
        {
            corporateRewardDAL = new Mock<ICorporateRewardsDAL>();
            targetToTest = new CorporateRewardManager(corporateRewardDAL.Object);
        }



        #endregion

        #region Test Cases

        /// <summary>
        /// Tests the player bulk insert when correct corporate reward information is provided then correct data is processed.
        /// </summary>
        [TestMethod]
        public void Test_PlayerBulkInsert_WhenCorrectCorporateRewardInfoIsProvided_ThenCorrectDataIsProcessed()
        {
            // Arrange
            CorporateRewardInfo rewardInfo = new CorporateRewardInfo()
            {
                AssociatedProperties = new List<Entity.Property>(),
                AssociatedPlayers = new List<PlayerInfo>()
                {
                    new PlayerInfo()
                    {
                        UniversalPlayerId = PlayerId1, IsEarner = true, IsRedeemer = false, Active = true, IsActive = true,
                        FIRSTNAME = "A", TITLE = "Mr", Suffix = "Jr"
                        
                    }
                }
            };

            corporateRewardDAL.Setup(x=>x.PlayerCorporateInfoBulkInsert(rewardInfo)).Returns(true);


            // Act and Assert
            Assert.IsTrue(targetToTest.PlayerBulkInsert(rewardInfo));
        }

        /// <summary>
        /// Tests the player bulk insert when corporate reward information is null provided then incorrect data is processed.
        /// </summary>
        [TestMethod]
        public void Test_PlayerBulkInsert_WhenCorporateRewardInfoIsNullProvided_ThenIncorrectDataIsProcessed()
        {
            // Arrange
            CorporateRewardInfo rewardInfo = null;

            corporateRewardDAL.Setup(x => x.PlayerCorporateInfoBulkInsert(rewardInfo)).Returns(false);


            // Act and Assert
            Assert.IsFalse(targetToTest.PlayerBulkInsert(rewardInfo));
        }

        /// <summary>
        /// Inserts the corporate reward success.
        /// </summary>
        [TestMethod]
        public void InsertCorporateReward_Success()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.CorporateReward_Insert(It.IsAny<CorporateRewardInfo>())).Returns(1);

            //Act
            long corporateRewardId = targetToTest.InsertCorporateReward(new CorporateRewardInfo());

            //Assert
            Assert.AreEqual(1, corporateRewardId);
        }

        [TestMethod]
        public void InsertCorporateReward_ThrowsException()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.CorporateReward_Insert(It.IsAny<CorporateRewardInfo>())).Throws(new Exception { });

            try
            {
                //Act
                targetToTest.InsertCorporateReward(new CorporateRewardInfo());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void GetCorporateReward_Success()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.CorporateReward_Get(It.IsAny<long>())).Returns(new List<CorporateRewardInfo>() { new CorporateRewardInfo() { CorporateRewardID = 1} });

            //Act
            List<CorporateRewardInfo> corporateRewards = targetToTest.GetCorporateReward(1);

            //Assert
            Assert.IsTrue(corporateRewards.Any());
            Assert.AreEqual(1, corporateRewards.Count);
        }

        [TestMethod]
        public void GetCorporateReward_ThrowsException()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.CorporateReward_Get(It.IsAny<long>())).Throws(new Exception { });

            try
            {
                //Act
                targetToTest.GetCorporateReward(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Updates the corporate reward success.
        /// </summary>
        [TestMethod]
        public void UpdateCorporateReward_Success()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.CorporateReward_Update(It.IsAny<CorporateRewardInfo>())).Returns(1);

            //Act
            long corporateRewardId = targetToTest.UpdateCorporateReward(new CorporateRewardInfo());

            //Assert
            Assert.AreEqual(1, corporateRewardId);
        }

        /// <summary>
        /// Updates the corporate reward throws exception.
        /// </summary>
        [TestMethod]
        public void UpdateCorporateReward_ThrowsException()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.CorporateReward_Update(It.IsAny<CorporateRewardInfo>())).Throws(new Exception { });

            try
            {
                //Act
                targetToTest.UpdateCorporateReward(new CorporateRewardInfo());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void InsertCorporateRewardAdjustment_Success()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.USP_UC_PL_CorporateRewardAdjustment_Insert(It.IsAny<CorporateRewardInfo>())).Returns(1);

            //Act
            long corporateRewardId = targetToTest.InsertCorporateRewardAdjustment(new CorporateRewardInfo());

            //Assert
            Assert.AreEqual(1, corporateRewardId);
        }

        [TestMethod]
        public void InsertCorporateRewardAdjustment_ThrowsException()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.USP_UC_PL_CorporateRewardAdjustment_Insert(It.IsAny<CorporateRewardInfo>())).Throws(new Exception { });

            try
            {
                //Act
                targetToTest.InsertCorporateRewardAdjustment(new CorporateRewardInfo());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_GetPropertyCorporateRewardMapping_When_ValidData()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.USP_UC_X_PropertyCorporateRewardMapping_Get(It.IsAny<long>())).Returns(new List<Property> {
                new Property
                {
                    IsPropertyGroup=true,
                    IsSelected=true,
                    PropertyId=01,
                    PropertyName="MC"
                }
            });

            //Act
            var actual = targetToTest.GetPropertyCorporateRewardMapping(2567);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        [TestMethod]
        public void Execute_GetPropertyCorporateRewardMapping_Throws_Exception()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.USP_UC_X_PropertyCorporateRewardMapping_Get(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            List<Property> actual = null;
            try
            {
                actual = targetToTest.GetPropertyCorporateRewardMapping(2567);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_USP_UC_PL_PlayerCorporateRewardMapping_Get_Throws_Exception()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.USP_UC_PL_PlayerCorporateRewardMapping_Get(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            try
            {
                var actual = targetToTest.GetPlayerCorporateRewardMapping(2567, "Moq");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_GetRewardRunningBalances_When_ValidData()
        {
            //Arrange
            _ = corporateRewardDAL.Setup(x => x.GetRewardRunningBalances(It.IsAny<long>())).Returns(new List<RewardRunningBalance> {
                new RewardRunningBalance
                {
                    TransactionId = 2567,
                    TransactionDateTime = DateTime.Now,
                    TransactionType = "Moq",
                    PatronId = "Moq",
                    Location = "Moq",
                    Amount = 2567,
                    Balance = 2567
                }
            });

            //Act
            List<RewardRunningBalance> actual = targetToTest.GetRewardRunningBalances(2567);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        [TestMethod]
        public void Execute_GetRewardRedemptionDetail_Throws_Exception()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.GetRewardRedemptionDetail(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            try
            {
                var actual = targetToTest.GetRewardRedemptionDetail(2567);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Tests GetPlayerCorporateRewardMapping when valid data is provided.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerCorporateRewardMapping_When_ValidData()
        {
            //Arrange
            var expectedRewardInfo = new CorporateRewardInfo
            {
                CorporateRewardID = 2567,
                Name = "Test Reward",
                Active = true
            };
            corporateRewardDAL.Setup(x => x.USP_UC_PL_PlayerCorporateRewardMapping_Get(It.IsAny<long>(), It.IsAny<string>()))
                              .Returns(expectedRewardInfo);

            //Act
            var actual = targetToTest.GetPlayerCorporateRewardMapping(2567, PlayerId1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2567, actual.CorporateRewardID);
            Assert.AreEqual("Test Reward", actual.Name);
            Assert.IsTrue(actual.Active);
        }

        /// <summary>
        /// Tests GetPlayerCorporateRewardMapping when no mapping exists returns null.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerCorporateRewardMapping_When_NoMappingExists_ReturnsNull()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.USP_UC_PL_PlayerCorporateRewardMapping_Get(It.IsAny<long>(), It.IsAny<string>()))
                              .Returns((CorporateRewardInfo)null);

            //Act
            var actual = targetToTest.GetPlayerCorporateRewardMapping(9999, "NonExistentPlayer");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Tests GetRewardRunningBalances when exception is thrown.
        /// </summary>
        [TestMethod]
        public void Execute_GetRewardRunningBalances_Throws_Exception()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.GetRewardRunningBalances(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            List<RewardRunningBalance> actual = null;
            try
            {
                actual = targetToTest.GetRewardRunningBalances(2567);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.IsNull(actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Tests GetRewardRunningBalances when no balances exist returns empty list.
        /// </summary>
        [TestMethod]
        public void Execute_GetRewardRunningBalances_When_NoBalancesExist_ReturnsEmptyList()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.GetRewardRunningBalances(It.IsAny<long>()))
                              .Returns(new List<RewardRunningBalance>());

            //Act
            var actual = targetToTest.GetRewardRunningBalances(9999);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Tests GetRewardRedemptionDetail when valid data is provided.
        /// </summary>
        [TestMethod]
        public void Execute_GetRewardRedemptionDetail_When_ValidData()
        {
            //Arrange
            var expectedDetail = new RewardRedemptionDetail
            {
                Location = "Test Location",
                Amount = 100.50m,
                PlayerId = PlayerId1,
                TransactionDateTime = DateTime.Now,
                OutletId = 1,
                GamingDate = DateTime.Today
            };
            corporateRewardDAL.Setup(x => x.GetRewardRedemptionDetail(It.IsAny<long>()))
                              .Returns(expectedDetail);

            //Act
            var actual = targetToTest.GetRewardRedemptionDetail(2567);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Test Location", actual.Location);
            Assert.AreEqual(100.50m, actual.Amount);
            Assert.AreEqual(PlayerId1, actual.PlayerId);
            Assert.AreEqual(1, actual.OutletId);
        }

        /// <summary>
        /// Tests GetRewardRedemptionDetail when no detail exists returns null.
        /// </summary>
        [TestMethod]
        public void Execute_GetRewardRedemptionDetail_When_NoDetailExists_ReturnsNull()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.GetRewardRedemptionDetail(It.IsAny<long>()))
                              .Returns((RewardRedemptionDetail)null);

            //Act
            var actual = targetToTest.GetRewardRedemptionDetail(9999);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Tests GetCorporateReward when null corporateRewardID is provided returns all rewards.
        /// </summary>
        [TestMethod]
        public void GetCorporateReward_When_NullCorporateRewardID_ReturnsAllRewards()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.CorporateReward_Get(null)).Returns(new List<CorporateRewardInfo>()
            {
                new CorporateRewardInfo() { CorporateRewardID = 1 },
                new CorporateRewardInfo() { CorporateRewardID = 2 },
                new CorporateRewardInfo() { CorporateRewardID = 3 }
            });

            //Act
            List<CorporateRewardInfo> corporateRewards = targetToTest.GetCorporateReward(null);

            //Assert
            Assert.IsNotNull(corporateRewards);
            Assert.AreEqual(3, corporateRewards.Count);
        }

        /// <summary>
        /// Tests GetCorporateReward when no rewards exist returns empty list.
        /// </summary>
        [TestMethod]
        public void GetCorporateReward_When_NoRewardsExist_ReturnsEmptyList()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.CorporateReward_Get(It.IsAny<long>())).Returns(new List<CorporateRewardInfo>());

            //Act
            List<CorporateRewardInfo> corporateRewards = targetToTest.GetCorporateReward(9999);

            //Assert
            Assert.IsNotNull(corporateRewards);
            Assert.AreEqual(0, corporateRewards.Count);
        }

        #endregion

    }
}

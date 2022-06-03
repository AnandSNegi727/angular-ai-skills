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
                        UniversalPlayerId = PlayerId1, IsEarner = true, IsRedeemer = false, Active = true, IsActive = true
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
        public void InsertPropertyCorporateRewardMapping_Success()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.USP_UC_X_PropertyCorporateRewardMapping_Insert(It.IsAny<long>(), It.IsAny<string>())).Returns("1");

            //Act
            string corporateRewardId = targetToTest.InsertPropertyCorporateRewardMapping(1, string.Empty);

            //Assert
            Assert.AreEqual("1", corporateRewardId);
        }

        [TestMethod]
        public void InsertPropertyCorporateRewardMapping_ThrowsException()
        {
            //Arrange
            corporateRewardDAL.Setup(x => x.USP_UC_X_PropertyCorporateRewardMapping_Insert(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception { });

            try
            {
                //Act
                targetToTest.InsertPropertyCorporateRewardMapping(1, string.Empty);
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

        #endregion

    }
}

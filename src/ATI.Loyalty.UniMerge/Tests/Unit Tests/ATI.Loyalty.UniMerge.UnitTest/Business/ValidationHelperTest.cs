using System;
using System.Collections.Generic;
using System.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.DataStore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using UniMerge.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Business;
using UniMerge.Common;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Flag;
using ATI.Loyalty.Models.Enums.Flag;

namespace UniMerge.UnitTest.Business
{
    [TestClass]
    public class ValidationHelperTest
    {
        #region Constants
        private const string PBTCashAccountErrorMessage = "Action not allowed due to Account Status - Active PBT Cash Account";
        private const string InactivePBTCashAccountErrorMessage = "Action not allowed due to Account Status - Inactive PBT Cash Account with Balance";
        #endregion

        #region Private Variables
        private static Mock<IUniMergeWebService> _uniMergeWebService = null;
        private static ValidationHelper _validationHelper = null;
        public string _errormsg = string.Empty;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [ClassInitialize]
        public static void ValidationHelperTestClassInitialize(TestContext ctx)
        {
            _uniMergeWebService = new Mock<IUniMergeWebService>();
            _validationHelper = new ValidationHelper(_uniMergeWebService.Object);
        }

        [TestInitialize]
        public void TestInitializer()
        {
            _uniMergeWebService.Setup(fake => fake.InsertMergeFailedForValidation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Verifiable();
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _uniMergeWebService.Reset();
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the when is same player success.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsSamePlayer_True()
        {
            //Arrange
            UniMerge.Entities.SingleMergeDetail _mergeDetail = new UniMerge.Entities.SingleMergeDetail()
            {
                MergeEnquirySessionId = 1,
                VictimPlayer = new PlayerInfo
                {
                    PlayerId = 1
                },
                SurvivorPlayer = new PlayerInfo
                {
                    PlayerId = 1
                }
            };

            //Act
            bool result = _validationHelper.IsSamePlayer(_mergeDetail, out _errormsg);

            //Assert
            Assert.AreEqual(Constants.VictimSurvivorIdentical, _errormsg);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when is same player false.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsSamePlayer_False()
        {
            //Arrange
            SingleMergeDetail _mergeDetail = new SingleMergeDetail()
            {
                MergeEnquirySessionId = 1,
                VictimPlayer = new PlayerInfo
                {
                    PlayerId = 1
                },
                SurvivorPlayer = new PlayerInfo
                {
                    PlayerId = 2
                }
            };

            //Act
            bool result = _validationHelper.IsSamePlayer(_mergeDetail, out _errormsg);

            //Assert
            Assert.IsNull(null, _errormsg);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the when is player merged true.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsPlayerMerged_True()
        {
            //Arrange
            SingleMergeDetail _mergeDetail = new SingleMergeDetail()
            {
                MergeEnquirySessionId = 1,
                VictimPlayer = new PlayerInfo
                {
                    PlayerId = 1
                },
                SurvivorPlayer = new PlayerInfo
                {
                    PlayerId = 2
                }
            };

            _uniMergeWebService.Setup(fake => fake.CheckMergeStatus(It.IsAny<long>(), It.IsAny<long>())).Returns(2);

            //Act
            bool result = _validationHelper.IsPlayerMerged(_mergeDetail, out _errormsg);

            //Assert
            Assert.IsNotNull(_errormsg);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when is player merged false.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsPlayerMerged_False()
        {
            //Arrange
            SingleMergeDetail _mergeDetail = new SingleMergeDetail()
            {
                MergeEnquirySessionId = 1,
                VictimPlayer = new PlayerInfo
                {
                    PlayerId = 1
                },
                SurvivorPlayer = new PlayerInfo
                {
                    PlayerId = 2
                }
            };

            _uniMergeWebService.Setup(fake => fake.CheckMergeStatus(It.IsAny<long>(), It.IsAny<long>())).Returns(0);

            //Act
            bool result = _validationHelper.IsPlayerMerged(_mergeDetail, out _errormsg);

            //Assert
            Assert.IsNull(_errormsg);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the when is merge validate false.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsMergeValidate_False()
        {
            //Arrange
            _uniMergeWebService.Setup(fake => fake.MergeValidate(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns("MergeValidateFail");
            SingleMergeDetail _mergeDetail = new SingleMergeDetail()
            {
                MergeEnquirySessionId = 1,
                VictimPlayer = new PlayerInfo
                {
                    PlayerId = 1
                },
                SurvivorPlayer = new PlayerInfo
                {
                    PlayerId = 1
                }
            };

            //Act
            bool result = _validationHelper.IsMergeValidate(_mergeDetail, out _errormsg);

            //Assert
            Assert.IsNotNull(_errormsg);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the when is merge validate true.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsMergeValidate_True()
        {
            //Arrange
            _uniMergeWebService.Setup(fake => fake.MergeValidate(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(string.Empty);
            SingleMergeDetail _mergeDetail = new SingleMergeDetail()
            {
                MergeEnquirySessionId = 1,
                VictimPlayer = new PlayerInfo
                {
                    PlayerId = 1
                },
                SurvivorPlayer = new PlayerInfo
                {
                    PlayerId = 1
                }
            };

            //Act
            bool result = _validationHelper.IsMergeValidate(_mergeDetail, out _errormsg);

            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when is victim player true.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsVictimPlayer_True()
        {
            //Arrange
            PlayerInfo _victimPlayerInfo = new PlayerInfo()
            {
                PlayerId = 1,
                UniversalPlayerId = "Test001",
                PlayerName = "Test Victim",
                IsPlayerVictim = true
            };

            PlayerInfo _survivorPlayerInfo = new PlayerInfo()
            {
                PlayerId = 2,
                UniversalPlayerId = "Test002",
                PlayerName = "Test Survivor",
                IsPlayerVictim = false
            };

            //Act
            bool result = _validationHelper.IsVictimPlayer(_victimPlayerInfo, _survivorPlayerInfo, out _errormsg);

            //Assert
            Assert.IsNotNull(_errormsg);
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void Execute_When_SurvivorIsVictimPlayer_True()
        {
            //Arrange
            PlayerInfo _victimPlayerInfo = new PlayerInfo()
            {
                PlayerId = 1,
                UniversalPlayerId = "Test001",
                PlayerName = "Test Victim",
                IsPlayerVictim = false
            };

            PlayerInfo _survivorPlayerInfo = new PlayerInfo()
            {
                PlayerId = 2,
                UniversalPlayerId = "Test002",
                PlayerName = "Test Survivor",
                IsPlayerVictim = true
            };

            //Act
            bool result = _validationHelper.IsVictimPlayer(_victimPlayerInfo, _survivorPlayerInfo, out _errormsg);

            //Assert
            Assert.IsNotNull(_errormsg);
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void Execute_IsPlayerAccountFrozen_WhenFrozenAccount_TrueWithProperError()
        {
            // Arrange
            List<PlayerPromoAccount> playerPromoAccounts = new List<PlayerPromoAccount>()
            {
                new PlayerPromoAccount()
                {
                    UniversalPlayerId = "AX000000001",
                    Frozen = true
                }
            };
            _uniMergeWebService.Setup(x => x.FreezePlayerPromoAccount(It.IsAny<List<PlayerPromoAccount>>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ATI.Loyalty.Common.Shared.CoreCommonEnums.BucketType>(), It.IsAny<bool>())).Returns(playerPromoAccounts);
            SingleMergeDetail singleMergeDetail = new SingleMergeDetail()
            {
                CurrentStep = 1,
                SurvivorPlayer = new PlayerInfo()
                {
                    PlayerId = 10,
                    UniversalPlayerId = "AX000000001"
                },
                VictimPlayer = new PlayerInfo()
                {
                    PlayerId = 11,
                    UniversalPlayerId = "AX000000002"
                }
            };

            // Act and Assert
            Assert.IsTrue(_validationHelper.IsPlayerAccountFrozen(singleMergeDetail, out string errorMessage));
            Assert.AreEqual(errorMessage, "AX000000001  is having Frozen Bucket(s).");
        }

        [TestMethod]
        public void Execute_IsPlayerAccountFrozen_WhenNoFrozenAccount_FalseWithNoError()
        {
            // Arrange
            List<PlayerPromoAccount> playerPromoAccounts = new List<PlayerPromoAccount>()
            {
                new PlayerPromoAccount()
                {
                    UniversalPlayerId = "AX000000001",
                    Frozen = false
                }
            };
            _uniMergeWebService.Setup(x => x.FreezePlayerPromoAccount(It.IsAny<List<PlayerPromoAccount>>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ATI.Loyalty.Common.Shared.CoreCommonEnums.BucketType>(), It.IsAny<bool>())).Returns(playerPromoAccounts);
            SingleMergeDetail singleMergeDetail = new SingleMergeDetail()
            {
                CurrentStep = 1,
                SurvivorPlayer = new PlayerInfo()
                {
                    PlayerId = 10,
                    UniversalPlayerId = "AX000000001"
                },
                VictimPlayer = new PlayerInfo()
                {
                    PlayerId = 11,
                    UniversalPlayerId = "AX000000002"
                }
            };

            // Act and Assert
            Assert.IsFalse(_validationHelper.IsPlayerAccountFrozen(singleMergeDetail, out string errorMessage));
            Assert.IsNull(errorMessage);
        }

        [TestMethod]
        public void Execute_IsPlayerAccountFrozen_WhenNoFrozenAccount_TrueWithProperError()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.FreezePlayerPromoAccount(It.IsAny<List<PlayerPromoAccount>>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ATI.Loyalty.Common.Shared.CoreCommonEnums.BucketType>(), It.IsAny<bool>()));
            SingleMergeDetail singleMergeDetail = new SingleMergeDetail()
            {
                CurrentStep = 1,
                SurvivorPlayer = new PlayerInfo()
                {
                    PlayerId = 10,
                    UniversalPlayerId = "AX000000001"
                },
                VictimPlayer = new PlayerInfo()
                {
                    PlayerId = 11,
                    UniversalPlayerId = "AX000000002"
                }
            };

            // Act and Assert
            Assert.IsTrue(_validationHelper.IsPlayerAccountFrozen(singleMergeDetail, out string errorMessage));
            Assert.AreEqual(errorMessage, "Failed !! Something Went Wrong. Please try again.");

        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Execute_IsPlayerAccountFrozen_WhenException_Exception()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.FreezePlayerPromoAccount(It.IsAny<List<PlayerPromoAccount>>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ATI.Loyalty.Common.Shared.CoreCommonEnums.BucketType>(), It.IsAny<bool>())).Throws(new InvalidOperationException());
            SingleMergeDetail singleMergeDetail = new SingleMergeDetail()
            {
                CurrentStep = 1,
                SurvivorPlayer = new PlayerInfo()
                {
                    PlayerId = 10,
                    UniversalPlayerId = "AX000000001"
                },
                VictimPlayer = new PlayerInfo()
                {
                    PlayerId = 11,
                    UniversalPlayerId = "AX000000002"
                }
            };

            // Act and Assert
            _validationHelper.IsPlayerAccountFrozen(singleMergeDetail, out string errorMessage);

        }

        [TestMethod]
        public void Execute_IsPlayerHasFrozenGroup_WhenFrozenAccount_TrueWithProperError()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.IsPlayerHasFrozenGroup(It.IsAny<long>())).Returns(true);
            
            SingleMergeDetail singleMergeDetail = new SingleMergeDetail()
            {
                CurrentStep = 1,
                SurvivorPlayer = new PlayerInfo()
                {
                    PlayerId = 10,
                    UniversalPlayerId = "AX000000001"
                },
                VictimPlayer = new PlayerInfo()
                {
                    PlayerId = 11,
                    UniversalPlayerId = "AX000000002"
                }
            };

            // Act and Assert
            Assert.IsTrue(_validationHelper.IsPlayerHasFrozenGroup(singleMergeDetail, out string errorMessage));
            Assert.AreEqual(errorMessage, "AX000000001 is having Frozen Group(s).");
        }

        [TestMethod]
        public void Execute_IsPlayerHasFrozenGroup_WhenNoFrozenAccount_FalseWithNoError()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.IsPlayerHasFrozenGroup(It.IsAny<long>())).Returns(false);
            SingleMergeDetail singleMergeDetail = new SingleMergeDetail()
            {
                CurrentStep = 1,
                SurvivorPlayer = new PlayerInfo()
                {
                    PlayerId = 10,
                    UniversalPlayerId = "AX000000001"
                },
                VictimPlayer = new PlayerInfo()
                {
                    PlayerId = 11,
                    UniversalPlayerId = "AX000000002"
                }
            };

            // Act and Assert
            Assert.IsFalse(_validationHelper.IsPlayerHasFrozenGroup(singleMergeDetail, out string errorMessage));
            Assert.IsNull(errorMessage);
        }

        [TestMethod]
        public void Test_IsPlayerCreditOrLimited_WhenVictimPlayerIsCreditAndLimited()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(11)).Returns(new List<string> { "Credit", "Credit Limited" });
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(12)).Returns(new List<string>());
            PlayerInfo victim = new PlayerInfo() { PlayerId = 11, UniversalPlayerId = "AX000000001" };
            PlayerInfo survivor = new PlayerInfo() { PlayerId = 12, UniversalPlayerId = "AX000000002" };
            App.CanMergeCreditLimitedPlayer = true;
            // Act and Assert
            Assert.IsTrue(_validationHelper.IsPlayerCreditOrLimited(victim, survivor, out string error));
            Assert.AreEqual(error, "Merge cannot be performed for Credit/Credit Limited Player");
        }

        [TestMethod]
        public void Test_IsPlayerCreditOrLimited_WhenSurvivorPlayerIsCreditAndLimited_WithMergePermission()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(11)).Returns(new List<string>());
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(12)).Returns(new List<string> { "Credit", "Credit Limited" });
            App.CanMergeCreditLimitedPlayer = true;
            PlayerInfo victim = new PlayerInfo() { PlayerId = 11, UniversalPlayerId = "AX000000001" };
            PlayerInfo survivor = new PlayerInfo() { PlayerId = 12, UniversalPlayerId = "AX000000002" };

            // Act and Assert
            Assert.IsFalse(_validationHelper.IsPlayerCreditOrLimited(victim, survivor, out string error));
            Assert.IsNull(error);
        }

        [TestMethod]
        public void Test_IsPlayerCreditOrLimited_WhenSurvivorPlayerIsCreditAndLimited_NoMergePermission()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(11)).Returns(new List<string>());
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(12)).Returns(new List<string> { "Credit", "Credit Limited" });
            App.CanMergeCreditLimitedPlayer = false;
            PlayerInfo victim = new PlayerInfo() { PlayerId = 11, UniversalPlayerId = "AX000000001" };
            PlayerInfo survivor = new PlayerInfo() { PlayerId = 12, UniversalPlayerId = "AX000000002" };

            // Act and Assert
            Assert.IsTrue(_validationHelper.IsPlayerCreditOrLimited(victim, survivor, out string error));
            Assert.AreEqual(error, "User does not have permission to Merge Credit/Credit Limited Player");
        }

        [TestMethod]
        public void Test_IsPlayerCreditOrLimited_WhenBothPlayersAreNotCreditAndLimited()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(11)).Returns(new List<string>());
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(12)).Returns(new List<string>());
            PlayerInfo victim = new PlayerInfo() { PlayerId = 11, UniversalPlayerId = "AX000000001" };
            PlayerInfo survivor = new PlayerInfo() { PlayerId = 12, UniversalPlayerId = "AX000000002" };
            App.CanMergeCreditLimitedPlayer = true;
            // Act and Assert
            Assert.IsFalse(_validationHelper.IsPlayerCreditOrLimited(victim, survivor, out string error));
            Assert.IsNull(error);
        }

        /// <summary>
        /// Executes the when is victim player false.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsVictimPlayer_False()
        {
            //Arrange
            PlayerInfo _victimPlayerInfo = new PlayerInfo()
            {
                PlayerId = 1,
                UniversalPlayerId = "Test001",
                PlayerName = "Test Victim",
                IsPlayerVictim = false
            };

            PlayerInfo _survivorPlayerInfo = new PlayerInfo()
            {
                PlayerId = 2,
                UniversalPlayerId = "Test002",
                PlayerName = "Test Survivor",
                IsPlayerVictim = false
            };

            //Act
            bool result = _validationHelper.IsVictimPlayer(_victimPlayerInfo, _survivorPlayerInfo, out _errormsg);

            //Assert
            Assert.IsNull(_errormsg);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the when is player deceased true.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsPlayerDeceased_Victim_True()
        {
            //Arrange
            _uniMergeWebService.Setup(fake => fake.PlayerDeceased(It.IsAny<long>())).Returns(true);

            PlayerInfo _victimPlayerInfo = new PlayerInfo()
            {
                PlayerId = 1,
                UniversalPlayerId = "Test001",
                PlayerName = "Test Victim"
            };

            PlayerInfo _survivorPlayerInfo = new PlayerInfo()
            {
                PlayerId = 2,
                UniversalPlayerId = "Test002",
                PlayerName = "Test Survivor"
            };

            //Act
            bool result = _validationHelper.IsPlayerDeceased(_victimPlayerInfo, _survivorPlayerInfo, out _errormsg);

            //Assert
            Assert.AreEqual("Player is deceased.", _errormsg);
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void Execute_When_IsPlayerDeceased_True()
        {
            //Arrange
            _uniMergeWebService.Setup(fake => fake.PlayerDeceased(2)).Returns(true);

            PlayerInfo _victimPlayerInfo = new PlayerInfo()
            {
                PlayerId = 1,
                UniversalPlayerId = "Test001",
                PlayerName = "Test Victim"
            };

            PlayerInfo _survivorPlayerInfo = new PlayerInfo()
            {
                PlayerId = 2,
                UniversalPlayerId = "Test002",
                PlayerName = "Test Survivor"
            };

            //Act and Assert
            Assert.IsTrue(_validationHelper.IsPlayerDeceased(_victimPlayerInfo, _survivorPlayerInfo, out _errormsg));
            Assert.AreEqual("Player is deceased.", _errormsg);
        }

        /// <summary>
        /// Executes the when is player deceased false.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsPlayerDeceased_False()
        {
            //Arrange
            _uniMergeWebService.Setup(fake => fake.PlayerDeceased(It.IsAny<long>())).Returns(false);

            PlayerInfo _victimPlayerInfo = new PlayerInfo()
            {
                PlayerId = 1,
                UniversalPlayerId = "Test001",
                PlayerName = "Test Victim"
            };

            PlayerInfo _survivorPlayerInfo = new PlayerInfo()
            {
                PlayerId = 2,
                UniversalPlayerId = "Test002",
                PlayerName = "Test Survivor"
            };

            //Act
            bool result = _validationHelper.IsPlayerDeceased(_victimPlayerInfo, _survivorPlayerInfo, out _errormsg);

            //Assert
            Assert.IsNull(_errormsg);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the when is player tier expired true.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsPlayerTierExpired_VictimTrue()
        {
            //Arrange
            _uniMergeWebService.Setup(fake => fake.PlayerTierExpired(It.IsAny<long>())).Returns(true);

            PlayerInfo _victimPlayerInfo = new PlayerInfo()
            {
                PlayerId = 1,
                UniversalPlayerId = "Test001",
                PlayerName = "Test Victim"
            };

            PlayerInfo _survivorPlayerInfo = new PlayerInfo()
            {
                PlayerId = 2,
                UniversalPlayerId = "Test002",
                PlayerName = "Test Survivor"
            };

            //Act
            bool result = _validationHelper.IsPlayerTierExpired(_victimPlayerInfo, _survivorPlayerInfo, out _errormsg);

            //Assert
            Assert.AreEqual("Survivor or Victim account has an expired Tier.", _errormsg);
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void Execute_When_IsPlayerTierExpired_SurvivorTrue()
        {
            //Arrange
            _uniMergeWebService.Setup(fake => fake.PlayerTierExpired(2)).Returns(true);

            PlayerInfo _victimPlayerInfo = new PlayerInfo()
            {
                PlayerId = 1,
                UniversalPlayerId = "Test001",
                PlayerName = "Test Victim"
            };

            PlayerInfo _survivorPlayerInfo = new PlayerInfo()
            {
                PlayerId = 2,
                UniversalPlayerId = "Test002",
                PlayerName = "Test Survivor"
            };

            //Act
            bool result = _validationHelper.IsPlayerTierExpired(_victimPlayerInfo, _survivorPlayerInfo, out _errormsg);

            //Assert
            Assert.AreEqual("Survivor or Victim account has an expired Tier.", _errormsg);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when is player tier expired false.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsPlayerTierExpired_False()
        {
            //Arrange
            _uniMergeWebService.Setup(fake => fake.PlayerTierExpired(It.IsAny<long>())).Returns(false);

            PlayerInfo _victimPlayerInfo = new PlayerInfo()
            {
                PlayerId = 1,
                UniversalPlayerId = "Test001",
                PlayerName = "Test Victim"
            };

            PlayerInfo _survivorPlayerInfo = new PlayerInfo()
            {
                PlayerId = 2,
                UniversalPlayerId = "Test002",
                PlayerName = "Test Survivor"
            };

            //Act
            bool result = _validationHelper.IsPlayerTierExpired(_victimPlayerInfo, _survivorPlayerInfo, out _errormsg);

            //Assert
            Assert.IsNull(_errormsg);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the when is un merge validate true.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsUnMergeValidate_True()
        {
            //Arrange
            _uniMergeWebService.Setup(fake => fake.UnMergeValidate(It.IsAny<long>())).Returns(string.Empty);
            SingleMergeDetail _mergeDetail = new SingleMergeDetail()
            {
                MergeEnquirySessionId = 1,
                VictimPlayer = new PlayerInfo
                {
                    PlayerId = 1
                },
                SurvivorPlayer = new PlayerInfo
                {
                    PlayerId = 2
                }
            };

            //Act
            bool result = _validationHelper.IsUnMergeValidate(_mergeDetail, out _errormsg);

            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when is un merge validate false.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsUnMergeValidate_False()
        {
            //Arrange
            _uniMergeWebService.Setup(fake => fake.UnMergeValidate(It.IsAny<long>())).Returns("MergeValidateFail");
            SingleMergeDetail _mergeDetail = new SingleMergeDetail()
            {
                MergeEnquirySessionId = 1,
                VictimPlayer = new PlayerInfo
                {
                    PlayerId = 1
                },
                SurvivorPlayer = new PlayerInfo
                {
                    PlayerId = 2
                }
            };

            //Act
            bool result = _validationHelper.IsUnMergeValidate(_mergeDetail, out _errormsg);

            //Assert
            Assert.IsNotNull(_errormsg);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Tests the is restricted action when survivor restricted and victim validation requested error message resulted.
        /// </summary>
        [TestMethod]
        public void Test_IsRestrictedAction_WhenSurvivorRestrictedAndVictimValidationRequested_ErrorMessageResulted()
        {
            // Arrange
            string survivor_universalPlayerId = "CA000000001";
            string victim_universalPlayerId = "CA000000002";
            PlayerInfo survivor = new PlayerInfo() { UniversalPlayerId = survivor_universalPlayerId, PlayerId = 12 };
            PlayerInfo victim = new PlayerInfo() { UniversalPlayerId = victim_universalPlayerId, PlayerId = 13 };
            string errorMessage = string.Empty;
            App.CanMergeDAPPlayer = false;
            App.universalPropertyId = 1;
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = true, Restriction = Restrictions.MergeAccount, ExclusionPlan = new ExclusionPlan() { ExclusionPlanName = "Test Unimerge Exclusion Plan" } });
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });

            // Act
            var isRestricted = _validationHelper.IsRestrictedAction(victim, survivor, Restrictions.MergeAccount, out errorMessage, true);

            // Assert
            Assert.IsTrue(isRestricted);
            Assert.AreEqual("Action restricted for patron-CA000000001. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            Assert.AreNotEqual("Action restricted for patron-CA000000002. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
        }

        /// <summary>
        /// Tests the is restricted action when survivor restricted and victim validation requested and can merge dap player is true no error message resulted.
        /// </summary>
        [TestMethod]
        public void Test_IsRestrictedAction_WhenSurvivorRestrictedAndVictimValidationRequestedAndCanMergeDAPPlayerIsTrue_NoErrorMessageResulted()
        {
            // Arrange
            string survivor_universalPlayerId = "CA000000001";
            string victim_universalPlayerId = "CA000000002";
            PlayerInfo survivor = new PlayerInfo() { UniversalPlayerId = survivor_universalPlayerId, PlayerId = 12 };
            PlayerInfo victim = new PlayerInfo() { UniversalPlayerId = victim_universalPlayerId, PlayerId = 13 };
            string errorMessage = string.Empty;
            App.CanMergeDAPPlayer = true;
            App.universalPropertyId = 1;
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });

            // Act
            var isRestricted = _validationHelper.IsRestrictedAction(victim, survivor, Restrictions.MergeAccount, out errorMessage, true);

            // Assert
            Assert.IsFalse(isRestricted);
            Assert.IsTrue(string.IsNullOrWhiteSpace(errorMessage));
            Assert.AreNotEqual("Action restricted for patron-CA000000001. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            Assert.AreNotEqual("Action restricted for patron-CA000000002. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
        }

        /// <summary>
        /// Tests the is restricted action when survivor restricted and victim validation not requested error message resulted.
        /// </summary>
        [TestMethod]
        public void Test_IsRestrictedAction_WhenSurvivorRestrictedAndVictimValidationNotRequested_ErrorMessageResulted()
        {
            // Arrange
            string survivor_universalPlayerId = "CA000000001";
            string victim_universalPlayerId = "CA000000002";
            PlayerInfo survivor = new PlayerInfo() { UniversalPlayerId = survivor_universalPlayerId, PlayerId = 12 };
            PlayerInfo victim = new PlayerInfo() { UniversalPlayerId = victim_universalPlayerId, PlayerId = 13 };
            string errorMessage = string.Empty;
            App.CanMergeDAPPlayer = false;
            App.universalPropertyId = 1;
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = true, Restriction = Restrictions.MergeAccount, ExclusionPlan = new ExclusionPlan() { ExclusionPlanName = "Test Unimerge Exclusion Plan" } });
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });

            // Act
            var isRestricted = _validationHelper.IsRestrictedAction(victim, survivor, Restrictions.MergeAccount, out errorMessage, false);

            // Assert
            Assert.IsTrue(isRestricted);
            Assert.AreEqual("Action restricted for patron-CA000000001. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            Assert.AreNotEqual("Action restricted for patron-CA000000002. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Never);
        }

        /// <summary>
        /// Tests the is restricted action when survivor restricted and victim validation not requested and can merge dap player is true no error message resulted.
        /// </summary>
        [TestMethod]
        public void Test_IsRestrictedAction_WhenSurvivorRestrictedAndVictimValidationNotRequestedAndCanMergeDAPPlayerIsTrue_NoErrorMessageResulted()
        {
            // Arrange
            string survivor_universalPlayerId = "CA000000001";
            string victim_universalPlayerId = "CA000000002";
            PlayerInfo survivor = new PlayerInfo() { UniversalPlayerId = survivor_universalPlayerId, PlayerId = 12 };
            PlayerInfo victim = new PlayerInfo() { UniversalPlayerId = victim_universalPlayerId, PlayerId = 13 };
            string errorMessage = string.Empty;
            App.CanMergeDAPPlayer = true;
            App.universalPropertyId = 1;
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });

            // Act
            var isRestricted = _validationHelper.IsRestrictedAction(victim, survivor, Restrictions.MergeAccount, out errorMessage, false);

            // Assert
            Assert.IsFalse(isRestricted);
            Assert.IsTrue(string.IsNullOrWhiteSpace(errorMessage));
            Assert.AreNotEqual("Action restricted for patron-CA000000001. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            Assert.AreNotEqual("Action restricted for patron-CA000000002. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Never);
        }

        /// <summary>
        /// Tests the is restricted action when no player restricted and victim validation requested no error message resulted.
        /// </summary>
        [TestMethod]
        public void Test_IsRestrictedAction_WhenNoPlayerRestrictedAndVictimValidationRequested_NoErrorMessageResulted()
        {
            // Arrange
            string survivor_universalPlayerId = "CA000000001";
            string victim_universalPlayerId = "CA000000002";
            PlayerInfo survivor = new PlayerInfo() { UniversalPlayerId = survivor_universalPlayerId, PlayerId = 12 };
            PlayerInfo victim = new PlayerInfo() { UniversalPlayerId = victim_universalPlayerId, PlayerId = 13 };
            string errorMessage = string.Empty;
            App.CanMergeDAPPlayer = false;
            App.universalPropertyId = 1;
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });

            // Act
            var isRestricted = _validationHelper.IsRestrictedAction(victim, survivor, Restrictions.MergeAccount, out errorMessage, true);

            // Assert
            Assert.IsFalse(isRestricted);
            Assert.IsTrue(string.IsNullOrWhiteSpace(errorMessage));
            Assert.AreNotEqual("Action restricted for patron-CA000000001. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            Assert.AreNotEqual("Action restricted for patron-CA000000002. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
        }

        /// <summary>
        /// Tests the is restricted action when no player restricted and victim validation not requested no error message resulted.
        /// </summary>
        [TestMethod]
        public void Test_IsRestrictedAction_WhenNoPlayerRestrictedAndVictimValidationNotRequested_NoErrorMessageResulted()
        {
            // Arrange
            string survivor_universalPlayerId = "CA000000001";
            string victim_universalPlayerId = "CA000000002";
            PlayerInfo survivor = new PlayerInfo() { UniversalPlayerId = survivor_universalPlayerId, PlayerId = 12 };
            PlayerInfo victim = new PlayerInfo() { UniversalPlayerId = victim_universalPlayerId, PlayerId = 13 };
            string errorMessage = string.Empty;
            App.CanMergeDAPPlayer = false;
            App.universalPropertyId = 1;
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });

            // Act
            var isRestricted = _validationHelper.IsRestrictedAction(victim, survivor, Restrictions.MergeAccount, out errorMessage, false);

            // Assert
            Assert.IsFalse(isRestricted);
            Assert.IsTrue(string.IsNullOrWhiteSpace(errorMessage));
            Assert.AreNotEqual("Action restricted for patron-CA000000001. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            Assert.AreNotEqual("Action restricted for patron-CA000000002. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Never);
        }

        /// <summary>
        /// Tests the is restricted action when victim restricted and victim validation requested error message resulted.
        /// </summary>
        [TestMethod]
        public void Test_IsRestrictedAction_WhenVictimRestrictedAndVictimValidationRequested_ErrorMessageResulted()
        {
            // Arrange
            string survivor_universalPlayerId = "CA000000001";
            string victim_universalPlayerId = "CA000000002";
            PlayerInfo survivor = new PlayerInfo() { UniversalPlayerId = survivor_universalPlayerId, PlayerId = 12 };
            PlayerInfo victim = new PlayerInfo() { UniversalPlayerId = victim_universalPlayerId, PlayerId = 13 };
            string errorMessage = string.Empty;
            App.CanMergeDAPPlayer = false;
            App.universalPropertyId = 1;
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = true, Restriction = Restrictions.MergeAccount, ExclusionPlan = new ExclusionPlan() { ExclusionPlanName = "Test Unimerge Exclusion Plan" } });
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });

            // Act
            var isRestricted = _validationHelper.IsRestrictedAction(victim, survivor, Restrictions.MergeAccount, out errorMessage, true);

            // Assert
            Assert.IsTrue(isRestricted);
            Assert.AreEqual("Action restricted for patron-CA000000002. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            Assert.AreNotEqual("Action restricted for patron-CA000000001. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Never);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
        }

        /// <summary>
        /// Tests the is restricted action when victim restricted and victim validation requested and can merge dap player is true no error message resulted.
        /// </summary>
        [TestMethod]
        public void Test_IsRestrictedAction_WhenVictimRestrictedAndVictimValidationRequestedAndCanMergeDAPPlayerIsTrue_NoErrorMessageResulted()
        {
            // Arrange
            string survivor_universalPlayerId = "CA000000001";
            string victim_universalPlayerId = "CA000000002";
            PlayerInfo survivor = new PlayerInfo() { UniversalPlayerId = survivor_universalPlayerId, PlayerId = 12 };
            PlayerInfo victim = new PlayerInfo() { UniversalPlayerId = victim_universalPlayerId, PlayerId = 13 };
            string errorMessage = string.Empty;
            App.CanMergeDAPPlayer = true;
            App.universalPropertyId = 1;
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });

            // Act
            var isRestricted = _validationHelper.IsRestrictedAction(victim, survivor, Restrictions.MergeAccount, out errorMessage, true);

            // Assert
            Assert.IsFalse(isRestricted);
            Assert.IsTrue(string.IsNullOrWhiteSpace(errorMessage));
            Assert.AreNotEqual("Action restricted for patron-CA000000001. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            Assert.AreNotEqual("Action restricted for patron-CA000000002. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
        }

        /// <summary>
        /// Tests the is restricted action when victim restricted and victim validation not requested no error message resulted.
        /// </summary>
        [TestMethod]
        public void Test_IsRestrictedAction_WhenVictimRestrictedAndVictimValidationNotRequested_NoErrorMessageResulted()
        {
            // Arrange
            string survivor_universalPlayerId = "CA000000001";
            string victim_universalPlayerId = "CA000000002";
            PlayerInfo survivor = new PlayerInfo() { UniversalPlayerId = survivor_universalPlayerId, PlayerId = 12 };
            PlayerInfo victim = new PlayerInfo() { UniversalPlayerId = victim_universalPlayerId, PlayerId = 13 };
            string errorMessage = string.Empty;
            App.CanMergeDAPPlayer = false;
            App.universalPropertyId = 1;
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = true, Restriction = Restrictions.MergeAccount, ExclusionPlan = new ExclusionPlan() { ExclusionPlanName = "Test Unimerge Exclusion Plan" } });
            _uniMergeWebService.Setup(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer)).Returns(new PlayerRestriction() { IsRestricted = false, Restriction = Restrictions.MergeAccount });

            // Act
            var isRestricted = _validationHelper.IsRestrictedAction(victim, survivor, Restrictions.MergeAccount, out errorMessage, false);

            // Assert
            Assert.IsFalse(isRestricted);
            Assert.IsTrue(string.IsNullOrWhiteSpace(errorMessage));
            Assert.AreNotEqual("Action restricted for patron-CA000000001. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            Assert.AreNotEqual("Action restricted for patron-CA000000002. Exclusion Plan 'Test Unimerge Exclusion Plan' assigned to patron.", errorMessage);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), survivor_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Once);
            _uniMergeWebService.Verify(x => x.GetPlayerRestriction(It.IsAny<long>(), victim_universalPlayerId, Restrictions.MergeAccount, App.CanMergeDAPPlayer), Times.Never);
        }

        [TestMethod]
        public void Test_IsPlayerValid_ArchievedPlayer()
        {
            PlayerValid playerValid = new PlayerValid() { Archived = true, Dap = false, Deceased = false, IsDapOrSelfExcluded = false, Merged = false, PlayerId = 12, UniversalPlayerId = "CA000000001" };
            _uniMergeWebService.Setup(x => x.GetValidPlayer(It.IsAny<long>())).Returns(playerValid);

            Assert.IsFalse(_validationHelper.IsPlayerValid(12, "CA000000001", out string error, 12, 13));
            Assert.AreEqual(error, "CA000000001 Player is Archived.");
        }

        [TestMethod]
        public void Test_IsPlayerValid_DeceasedPlayer()
        {
            PlayerValid playerValid = new PlayerValid() { Archived = false, Dap = false, Deceased = true, IsDapOrSelfExcluded = false, Merged = false, PlayerId = 12, UniversalPlayerId = "CA000000001" };
            _uniMergeWebService.Setup(x => x.GetValidPlayer(It.IsAny<long>())).Returns(playerValid);

            Assert.IsFalse(_validationHelper.IsPlayerValid(12, "CA000000001", out string error, 12, 13));
            Assert.AreEqual(error, "CA000000001 Player is deceased.");
        }

        [TestMethod]
        public void Test_IsPlayerValid_MergedPlayer()
        {
            PlayerValid playerValid = new PlayerValid() { Archived = false, Dap = false, Deceased = false, IsDapOrSelfExcluded = false, Merged = true, PlayerId = 12, UniversalPlayerId = "CA000000001" };
            _uniMergeWebService.Setup(x => x.GetValidPlayer(It.IsAny<long>())).Returns(playerValid);

            Assert.IsFalse(_validationHelper.IsPlayerValid(12, "CA000000001", out string error, 12, 13));
            Assert.AreEqual(error, "CA000000001 is already a victim");
        }

        [TestMethod]
        public void Test_IsPlayerValid_ValidPlayer()
        {
            PlayerValid playerValid = new PlayerValid() { Archived = false, Dap = false, Deceased = false, IsDapOrSelfExcluded = false, Merged = false, PlayerId = 12, UniversalPlayerId = "CA000000001" };
            _uniMergeWebService.Setup(x => x.GetValidPlayer(It.IsAny<long>())).Returns(playerValid);

            Assert.IsTrue(_validationHelper.IsPlayerValid(12, "CA000000001", out string error, 12, 13));
            Assert.IsNull(error);
        }

        [TestMethod]
        public void Test_PlayerWalletAccountExists_PermissionAvailable()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.PlayerWalletAccountExists(12)).Returns(true);
            _uniMergeWebService.Setup(x => x.PlayerWalletAccountExists(13)).Returns(false);
            App.IsWalletMergeAllowed = true;

            // Act
            var result = _validationHelper.PlayerWalletAccountExists(12, 13, out string error);
            // Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(error);
        }

        [TestMethod]
        public void Test_PlayerWalletAccountExists_NoWalletAccount_PermissionNotAvailable()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.PlayerWalletAccountExists(12)).Returns(false);
            _uniMergeWebService.Setup(x => x.PlayerWalletAccountExists(13)).Returns(true);
            App.IsWalletMergeAllowed = false;

            // Act
            var result = _validationHelper.PlayerWalletAccountExists(12, 13, out string error);
            // Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(error);
        }

        [TestMethod]
        public void Test_PlayerWalletAccountExists_NoWalletAccount_PermissionAvailable()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.PlayerWalletAccountExists(12)).Returns(false);
            _uniMergeWebService.Setup(x => x.PlayerWalletAccountExists(13)).Returns(false);
            App.IsWalletMergeAllowed = true;

            // Act
            var result = _validationHelper.PlayerWalletAccountExists(12, 13, out string error);
            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(error, string.Empty);
        }

        [TestMethod]
        public void Test_IsVictimPlayerLinkedToSurvivor()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.GetLinkedPlayerAccounts(12)).Returns(new List<long>() { 13 });

            // Act
            var result = _validationHelper.IsVictimPlayerLinkedToSurvivor(12, 13, out string error);
            // Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(error);
        }

        [TestMethod]
        public void Test_IsVictimPlayerLinkedToSurvivor_NotLinked()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.GetLinkedPlayerAccounts(12)).Returns(new List<long>());

            // Act
            var result = _validationHelper.IsVictimPlayerLinkedToSurvivor(12, 13, out string error);
            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(error, string.Empty);
        }

        [TestMethod]
        public void PlayersContainPBTCashAccount_Success()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(11)).Returns(new List<string>());
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(12)).Returns(new List<string>());
            PlayerInfo victim = new PlayerInfo() { PlayerId = 11, UniversalPlayerId = "AX000000001" };
            PlayerInfo survivor = new PlayerInfo() { PlayerId = 12, UniversalPlayerId = "AX000000002" };
            // Act and Assert
            Assert.IsFalse(_validationHelper.HasActivePbtCashAccount(victim, survivor, out string error));
            Assert.IsNull(error);
        }

        [TestMethod]
        public void PbtCashActiveWithBalance()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.GetPlayerFlagAttributes(11, PlayerFlagType.PBTCash.GetDescription())).Returns(new List<PlayerPropertyFlag>() { new PlayerPropertyFlag() { Active = true, PropertyName = "PS", PlayerFlagJson = "[{\"Key\":\"Metadata\",\"Value\":\"Active\"}]" } });
            PlayerInfo victim = new PlayerInfo() { PlayerId = 11, UniversalPlayerId = "AX000000001" };
            PlayerInfo survivor = new PlayerInfo() { PlayerId = 12, UniversalPlayerId = "AX000000002" };
            // Act and Assert
            Assert.IsTrue(_validationHelper.HasActivePbtCashAccount(victim, survivor, out string error));
            Assert.AreEqual(error, PBTCashAccountErrorMessage);
        }

        [TestMethod]
        public void PbtCashInactiveWithBalance()
        {
            // Arrange
            _uniMergeWebService.Setup(x => x.GetPlayerFlagAttributes(11, PlayerFlagType.PBTCash.GetDescription())).Returns(new List<PlayerPropertyFlag>() { new PlayerPropertyFlag() { Active = false, PropertyName = "PS", PlayerFlagJson = "[{\"Key\":\"Metadata\",\"Value\":\"Inactive With Balance\"}]" } });
            PlayerInfo victim = new PlayerInfo() { PlayerId = 11, UniversalPlayerId = "AX000000001" };
            PlayerInfo survivor = new PlayerInfo() { PlayerId = 12, UniversalPlayerId = "AX000000002" };
            // Act and Assert
            Assert.IsTrue(_validationHelper.HasActivePbtCashAccount(victim, survivor, out string error));
            Assert.AreEqual(error, InactivePBTCashAccountErrorMessage);
        }
        [TestMethod]
        public void HasFrozenOasisAccount_When_playerFrozenOasisAccountNotExists()
        {
            //Arrange
            PlayerInfo victim = new PlayerInfo() { PlayerId = 11, UniversalPlayerId = "AX000000001" };
            PlayerInfo survivor = new PlayerInfo() { PlayerId = 12, UniversalPlayerId = "AX000000002" };
            string errorMsg = string.Empty;
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(It.IsAny<long>())).Returns(new List<string> { "Credit", "Credit Limited", "Frozen" });

            //Act
            bool result = _validationHelper.HasFrozenOasisAccount(victim, survivor,out errorMsg);

            //Assert
            Assert.IsTrue(result);
            Assert.AreEqual(result, true);
        }
        
        [TestMethod]
        public void HasFrozenOasisAccount_When_playerFrozenOasisAccountExists()
        {
            //Arrange
            PlayerInfo victim = new PlayerInfo() { PlayerId = 11, UniversalPlayerId = "AX000000001" };
            PlayerInfo survivor = new PlayerInfo() { PlayerId = 12, UniversalPlayerId = "AX000000002" };
            string errorMsg = string.Empty;
            _uniMergeWebService.Setup(x => x.GetPlayerFlagTypes(It.IsAny<long>())).Returns(new List<string> { "Credit", "Credit Limited"});

            //Act
            bool result = _validationHelper.HasFrozenOasisAccount(victim, survivor,out errorMsg);

            //Assert
            Assert.IsFalse(result);
            Assert.AreEqual(result, false);
        }

        #endregion
    }
}

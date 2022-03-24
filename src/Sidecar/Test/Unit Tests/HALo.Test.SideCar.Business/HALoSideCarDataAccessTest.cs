using HALo.SideCar.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using HA.Common.Authentication;
using HALo.SideCar.Entity;
using System.Collections.Generic;

namespace HALo.Test.SideCar.Business
{

    
    
    /// <summary>
    ///This is a test class for HALoSideCarDataAccessTest and is intended
    ///to contain all HALoSideCarDataAccessTest Unit Tests
    ///</summary>
    [TestClass()]
    public class HALoSideCarDataAccessTest
    {


        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region Additional test attributes
        // 
        //You can use the following additional attributes as you write your tests:
        //
        //Use ClassInitialize to run code before running the first test in the class
        //[ClassInitialize()]
        //public static void MyClassInitialize(TestContext testContext)
        //{
        //}
        //
        //Use ClassCleanup to run code after all tests in a class have run
        //[ClassCleanup()]
        //public static void MyClassCleanup()
        //{
        //}
        //
        //Use TestInitialize to run code before running each test
        //[TestInitialize()]
        //public void MyTestInitialize()
        //{
        //}
        //
        //Use TestCleanup to run code after each test has run
        //[TestCleanup()]
        //public void MyTestCleanup()
        //{
        //}
        //
        #endregion


        /*
        /// <summary>
        ///A test for HALoSideCarDataAccess Constructor
        ///</summary>
        [TestMethod()]
        public void HALoSideCarDataAccessConstructorTest()
        {
            HALoSideCarDataAccess target = new HALoSideCarDataAccess();
            Assert.Inconclusive("TODO: Implement code to verify target");
        }

        /// <summary>
        ///A test for ADCompleted
        ///</summary>
        [TestMethod()]
        public void ADCompletedTest()
        {
            IAsyncResult result = null; // TODO: Initialize to an appropriate value
            HALoSideCarDataAccess.ADCompleted(result);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for ActCompleted
        ///</summary>
        [TestMethod()]
        public void ActCompletedTest()
        {
            IAsyncResult result = null; // TODO: Initialize to an appropriate value
            HALoSideCarDataAccess.ActCompleted(result);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for AdjustUniversalPlayerIdLength
        ///</summary>
        [TestMethod()]
        public void AdjustUniversalPlayerIdLengthTest()
        {
            string strUnivPlayerId = string.Empty; // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = HALoSideCarDataAccess.AdjustUniversalPlayerIdLength(strUnivPlayerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for CreateADSHelper
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void CreateADSHelperTest()
        {
            ADConfigSettingsInfo objConfigDetails = null; // TODO: Initialize to an appropriate value
            ADSHelper expected = null; // TODO: Initialize to an appropriate value
            ADSHelper actual;
            actual = HALoSideCarDataAccess_Accessor.CreateADSHelper(objConfigDetails);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for FNCompleted
        ///</summary>
        [TestMethod()]
        public void FNCompletedTest()
        {
            IAsyncResult result = null; // TODO: Initialize to an appropriate value
            HALoSideCarDataAccess.FNCompleted(result);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetReturnValue
        ///</summary>
        [TestMethod()]
        public void GetReturnValueTest()
        {
            object adapter = null; // TODO: Initialize to an appropriate value
            string cmdName = string.Empty; // TODO: Initialize to an appropriate value
            Nullable<int> expected = new Nullable<int>(); // TODO: Initialize to an appropriate value
            Nullable<int> actual;
            actual = HALoSideCarDataAccess.GetReturnValue(adapter, cmdName);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetTierInfo
        ///</summary>
        [TestMethod()]
        public void GetTierInfoTest()
        {
            TierInfo objTier = null; // TODO: Initialize to an appropriate value
            List<TierInfo> expected = null; // TODO: Initialize to an appropriate value
            List<TierInfo> actual;
            actual = HALoSideCarDataAccess.GetTierInfo(objTier);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetallProperties
        ///</summary>
        [TestMethod()]
        public void GetallPropertiesTest()
        {
            List<PropertyInfo> expected = null; // TODO: Initialize to an appropriate value
            List<PropertyInfo> actual;
            actual = HALoSideCarDataAccess.GetallProperties();
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for ImgCompleted
        ///</summary>
        [TestMethod()]
        public void ImgCompletedTest()
        {
            IAsyncResult result = null; // TODO: Initialize to an appropriate value
            HALoSideCarDataAccess.ImgCompleted(result);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for InsertCompEaringDetals
        ///</summary>
        [TestMethod()]
        public void InsertCompEaringDetalsTest()
        {
            MomentumDollarInfo objMomentumDollars = null; // TODO: Initialize to an appropriate value
            bool expected = false; // TODO: Initialize to an appropriate value
            bool actual;
            actual = HALoSideCarDataAccess.InsertCompEaringDetals(objMomentumDollars);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for InsertTierPointDetails
        ///</summary>
        [TestMethod()]
        public void InsertTierPointDetailsTest()
        {
            StatusPointInfo objStatus = null; // TODO: Initialize to an appropriate value
            bool expected = false; // TODO: Initialize to an appropriate value
            bool actual;
            actual = HALoSideCarDataAccess.InsertTierPointDetails(objStatus);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for LinkCompleted
        ///</summary>
        [TestMethod()]
        public void LinkCompletedTest()
        {
            IAsyncResult result = null; // TODO: Initialize to an appropriate value
            HALoSideCarDataAccess.LinkCompleted(result);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for LogError
        ///</summary>
        [TestMethod()]
        public void LogErrorTest()
        {
            ErrorLogInfo objError = null; // TODO: Initialize to an appropriate value
            HALoSideCarDataAccess.LogError(objError);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for MissingCompleted
        ///</summary>
        [TestMethod()]
        public void MissingCompletedTest()
        {
            IAsyncResult result = null; // TODO: Initialize to an appropriate value
            HALoSideCarDataAccess.MissingCompleted(result);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for NameCompleted
        ///</summary>
        [TestMethod()]
        public void NameCompletedTest()
        {
            IAsyncResult result = null; // TODO: Initialize to an appropriate value
            HALoSideCarDataAccess.NameCompleted(result);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for SearchplayerInfo
        ///</summary>
        [TestMethod()]
        public void SearchplayerInfoTest()
        {
            PlayerInfo objInfo = null; // TODO: Initialize to an appropriate value
            List<PlayerSearch> expected = null; // TODO: Initialize to an appropriate value
            List<PlayerSearch> actual;
            actual = HALoSideCarDataAccess.SearchplayerInfo(objInfo);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for StatusCompleted
        ///</summary>
        [TestMethod()]
        public void StatusCompletedTest()
        {
            IAsyncResult result = null; // TODO: Initialize to an appropriate value
            HALoSideCarDataAccess.StatusCompleted(result);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for TierCompleted
        ///</summary>
        [TestMethod()]
        public void TierCompletedTest()
        {
            IAsyncResult result = null; // TODO: Initialize to an appropriate value
            HALoSideCarDataAccess.TierCompleted(result);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for adjustChoiceCredits
        ///</summary>
        [TestMethod()]
        public void adjustChoiceCreditsTest()
        {
            ChoiceCreditInfo objcredits = null; // TODO: Initialize to an appropriate value
            bool expected = false; // TODO: Initialize to an appropriate value
            bool actual;
            actual = HALoSideCarDataAccess.adjustChoiceCredits(objcredits);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for adjustplayerStatus
        ///</summary>
        [TestMethod()]
        public void adjustplayerStatusTest()
        {
            StatusInfo objstatus = null; // TODO: Initialize to an appropriate value
            bool expected = false; // TODO: Initialize to an appropriate value
            bool actual;
            actual = HALoSideCarDataAccess.adjustplayerStatus(objstatus);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getADFunctions
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getADFunctionsTest()
        {
            string GroupNames = string.Empty; // TODO: Initialize to an appropriate value
            List<ADGroupFunctions> expected = null; // TODO: Initialize to an appropriate value
            List<ADGroupFunctions> actual;
            actual = HALoSideCarDataAccess_Accessor.getADFunctions(GroupNames);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getADSettings
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getADSettingsTest()
        {
            ADConfigSettingsInfo expected = null; // TODO: Initialize to an appropriate value
            ADConfigSettingsInfo actual;
            actual = HALoSideCarDataAccess_Accessor.getADSettings();
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getADSettingsDetails
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getADSettingsDetailsTest()
        {
            string _LDAPPath = string.Empty; // TODO: Initialize to an appropriate value
            string DomainName = string.Empty; // TODO: Initialize to an appropriate value
            ADConfigSettingsInfo expected = null; // TODO: Initialize to an appropriate value
            ADConfigSettingsInfo actual;
            actual = HALoSideCarDataAccess_Accessor.getADSettingsDetails(_LDAPPath, DomainName);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getADSettingsDetails
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getADSettingsDetailsTest1()
        {
            string DomainName = string.Empty; // TODO: Initialize to an appropriate value
            ADConfigSettingsInfo expected = null; // TODO: Initialize to an appropriate value
            ADConfigSettingsInfo actual;
            actual = HALoSideCarDataAccess_Accessor.getADSettingsDetails(DomainName);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getADUserGroup
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getADUserGroupTest()
        {
            ADConfigSettingsInfo objConfigDetails = null; // TODO: Initialize to an appropriate value
            string userName = string.Empty; // TODO: Initialize to an appropriate value
            string password = string.Empty; // TODO: Initialize to an appropriate value
            List<ActiveDirectoryGroupInfo> expected = null; // TODO: Initialize to an appropriate value
            List<ActiveDirectoryGroupInfo> actual;
            actual = HALoSideCarDataAccess_Accessor.getADUserGroup(objConfigDetails, userName, password);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getAccountInfo
        ///</summary>
        [TestMethod()]
        public void getAccountInfoTest()
        {
            string PlayerId = string.Empty; // TODO: Initialize to an appropriate value
            string UniversalPlayerId = string.Empty; // TODO: Initialize to an appropriate value
            long PropertyId=0;
            AccountDetailsInfo expected = null; // TODO: Initialize to an appropriate value
            AccountDetailsInfo actual;
            actual = HALoSideCarDataAccess.getAccountInfo(PlayerId, UniversalPlayerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getAdjustLockType
        ///</summary>
        [TestMethod()]
        public void getAdjustLockTypeTest()
        {
            List<LockTypeInfo> expected = null; // TODO: Initialize to an appropriate value
            List<LockTypeInfo> actual;
            actual = HALoSideCarDataAccess.getAdjustLockType();
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getAdjustReasonCode
        ///</summary>
        [TestMethod()]
        public void getAdjustReasonCodeTest()
        {
            List<ReasonCodeInfo> expected = null; // TODO: Initialize to an appropriate value
            List<ReasonCodeInfo> actual;
            actual = HALoSideCarDataAccess.getAdjustReasonCode();
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getAllDomain
        ///</summary>
        [TestMethod()]
        public void getAllDomainTest()
        {
            List<DomainInfo> expected = null; // TODO: Initialize to an appropriate value
            List<DomainInfo> actual;
            actual = HALoSideCarDataAccess.getAllDomain();
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getChoiceCreditEarnings
        ///</summary>
        [TestMethod()]
        public void getChoiceCreditEarningsTest(long PlayerId)
        {
            List<ChoiceCreditEarningInfo> expected = null; // TODO: Initialize to an appropriate value
            List<ChoiceCreditEarningInfo> actual;
            actual = HALoSideCarDataAccess.getChoiceCreditEarnings(PlayerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }
        

        /// <summary>
        ///A test for getChoiceCreditSpendHistory
        ///</summary>
        [TestMethod()]
        public void getChoiceCreditSpendHistoryTest(string PlayerId)
        {
            List<ChoiceCreditSpentHistory> expected = null; // TODO: Initialize to an appropriate value
            List<ChoiceCreditSpentHistory> actual;
            actual = HALoSideCarDataAccess.getChoiceCreditSpendHistory(PlayerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getImage
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getImageTest()
        {
            string playerId = string.Empty; // TODO: Initialize to an appropriate value
            byte[] expected = null; // TODO: Initialize to an appropriate value
            byte[] actual;
            actual = HALoSideCarDataAccess_Accessor.getImage(playerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getLinkReasonCodes
        ///</summary>
        [TestMethod()]
        public void getLinkReasonCodesTest()
        {
            List<ReasonCodeInfo> expected = null; // TODO: Initialize to an appropriate value
            List<ReasonCodeInfo> actual;
            actual = HALoSideCarDataAccess.getLinkReasonCodes();
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getMessages
        ///</summary>
        [TestMethod()]
        public void getMessagesTest()
        {
            List<AppMessages> expected = null; // TODO: Initialize to an appropriate value
            List<AppMessages> actual;
            actual = HALoSideCarDataAccess.getMessages();
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getPlayerName
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getPlayerNameTest()
        {
            string universalplayerid = string.Empty; // TODO: Initialize to an appropriate value
            PlayerInf expected = null; // TODO: Initialize to an appropriate value
            PlayerInf actual;
            actual = HALoSideCarDataAccess_Accessor.getPlayerName(universalplayerid);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getPlayerPointsForAcct
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getPlayerPointsForAcctTest()
        {
            string PlayerId = string.Empty; // TODO: Initialize to an appropriate value
            List<PlayerPoints> expected = null; // TODO: Initialize to an appropriate value
            List<PlayerPoints> actual;
            actual = HALoSideCarDataAccess_Accessor.getPlayerPointsForAcct(PlayerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getPropertyList
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getPropertyListTest()
        {
            string GroupNames = string.Empty; // TODO: Initialize to an appropriate value
            List<propertyIdDet> expected = null; // TODO: Initialize to an appropriate value
            List<propertyIdDet> actual;
            actual = HALoSideCarDataAccess_Accessor.getPropertyList(GroupNames);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getStatesDetails
        ///</summary>
        [TestMethod()]
        public void getStatesDetailsTest()
        {
            List<StateDetails> expected = null; // TODO: Initialize to an appropriate value
            List<StateDetails> actual;
            actual = HALoSideCarDataAccess.getStatesDetails();
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getStatusCodeinfo
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getStatusCodeinfoTest()
        {
            string PlayerId = string.Empty; // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = HALoSideCarDataAccess_Accessor.getStatusCodeinfo(PlayerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getStatusHistory
        ///</summary>
        [TestMethod()]
        public void getStatusHistoryTest()
        {
            long PlayerId =0; // TODO: Initialize to an appropriate value
            List<StatusHistoryInfo> expected = null; // TODO: Initialize to an appropriate value
            List<StatusHistoryInfo> actual;
            actual = HALoSideCarDataAccess.getStatusHistory(PlayerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getStatusPointEarnings
        ///</summary>
        [TestMethod()]
        public void getStatusPointEarningsTest()
        {
            long playerID = 0; // TODO: Initialize to an appropriate value
            List<StatusPointInfo> expected = null; // TODO: Initialize to an appropriate value
            List<StatusPointInfo> actual;
            actual = HALoSideCarDataAccess.getStatusPointEarnings(playerID);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getTiers
        ///</summary>
        [TestMethod()]
        public void getTiersTest()
        {
            List<TierName> expected = null; // TODO: Initialize to an appropriate value
            List<TierName> actual;
            actual = HALoSideCarDataAccess.getTiers();
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getlinkPlayers
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getlinkPlayersTest()
        {
            string PlayerId = string.Empty; // TODO: Initialize to an appropriate value
            List<LinkPlayerinfo> expected = null; // TODO: Initialize to an appropriate value
            List<LinkPlayerinfo> actual;
            actual = HALoSideCarDataAccess_Accessor.getlinkPlayers(PlayerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getmissinginfo
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getmissinginfoTest()
        {
            string PlayerId = string.Empty; // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = HALoSideCarDataAccess_Accessor.getmissinginfo(PlayerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getplayerStatus
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getplayerStatusTest()
        {
            string playerId = string.Empty; // TODO: Initialize to an appropriate value
            long expected = 0; // TODO: Initialize to an appropriate value
            long actual;
            actual = HALoSideCarDataAccess_Accessor.getplayerStatus(playerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for getplayerTierInfo
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void getplayerTierInfoTest()
        {
            string PlayerId = string.Empty; // TODO: Initialize to an appropriate value
            TierInfoPlayer expected = null; // TODO: Initialize to an appropriate value
            TierInfoPlayer actual;
            actual = HALoSideCarDataAccess_Accessor.getplayerTierInfo(PlayerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for linkPlayer
        ///</summary>
        [TestMethod()]
        public void linkPlayerTest()
        {
            LinkInfo objLinkinfo = null; // TODO: Initialize to an appropriate value
            bool expected = false; // TODO: Initialize to an appropriate value
            bool actual;
            actual = HALoSideCarDataAccess.linkPlayer(objLinkinfo);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for reasonCodes
        ///</summary>
        [TestMethod()]
        public void reasonCodesTest()
        {
            List<ReasonCodeInfo> expected = null; // TODO: Initialize to an appropriate value
            List<ReasonCodeInfo> actual;
            actual = HALoSideCarDataAccess.reasonCodes();
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for unlinkPlayer
        ///</summary>
        [TestMethod()]
        public void unlinkPlayerTest()
        {
            LinkInfo objLinkinfo = null; // TODO: Initialize to an appropriate value
            bool expected = false; // TODO: Initialize to an appropriate value
            bool actual;
            actual = HALoSideCarDataAccess.unlinkPlayer(objLinkinfo);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for userAuthentication
        ///</summary>
        [TestMethod()]
        public void userAuthenticationTest()
        {
            string userName = "lmetest";
            string password = "House.adv10";
            string domainName = "LME.local";
            propertyIdDet objprop = null; // TODO: Initialize to an appropriate value
            propertyIdDet objpropExpected = null; // TODO: Initialize to an appropriate value
            List<ADGroupFunctions> objFunctions = null; // TODO: Initialize to an appropriate value
            List<ADGroupFunctions> objFunctionsExpected = null; // TODO: Initialize to an appropriate value
            bool expected = false; // TODO: Initialize to an appropriate value
            bool actual;
            actual = HALoSideCarDataAccess.userAuthentication(userName, password, domainName, out objprop, out objFunctions);
            Assert.AreEqual(objpropExpected, objprop);
            Assert.AreEqual(objFunctionsExpected, objFunctions);
            Assert.AreEqual(expected, actual);
        }
        */
        /// <summary>
        ///A test for GetCompBalance
        ///</summary>
        [TestMethod()]
        [DeploymentItem("HALo.SideCar.Business.dll")]
        public void GetCompBalanceTest()
        {
            string playerId = "G1003365001"; // TODO: Initialize to an appropriate value
            Decimal expected = -347.21M; // TODO: Initialize to an appropriate value
            Decimal actual = HALoSideCarDataAccess_Accessor.GetCompBalance(playerId);
            Assert.AreEqual(expected, actual);
        }

    }
}

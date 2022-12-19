using ATI.Loyalty.Doorman.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using ATI.Loyalty.Doorman.Common.Entity;
using System.Collections.Generic;

namespace ATI.Test.Loyalty.Doorman.Data
{


    /// <summary>
    ///This is a test class for LoyaltyDoormanDataTest and is intended
    ///to contain all LoyaltyDoormanDataTest Unit Tests
    ///</summary>
    [TestClass()]
    public class LoyaltyDoormanDataTest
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

        //You can use the following additional attributes as you write your tests:


        //Use ClassInitialize to run code before running the first test in the class
        //[ClassInitialize()]
        //public static void MyClassInitialize(TestContext testContext)
        //{
        //}

        //Use ClassCleanup to run code after all tests in a class have run
        //[ClassCleanup()]
        //public static void MyClassCleanup()
        //{
        //}

        //Use TestInitialize to run code before running each test
        //[TestInitialize()]
        //public void MyTestInitialize()
        //{
        //}

        //Use TestCleanup to run code after each test has run
        //[TestCleanup()]
        //public void MyTestCleanup()
        //{
        //}

        //#endregion


        ///// <summary>
        /////A test for LoyaltyDoormanData Constructor
        /////</summary>
        //[TestMethod()]
        //public void LoyaltyDoormanDataConstructorTest()
        //{
        //    LoyaltyDoormanData target = new LoyaltyDoormanData();
        //    Assert.IsNotNull(target);
        //}

        ///// <summary>
        /////A test for GetApplicationData
        /////</summary>
        //[TestMethod()]
        //public void GetApplicationDataTest()
        //{
        //    var actual = LoyaltyDoormanData.GetApplicationData();

        //    Assert.IsTrue(actual.ADDomains.Count > 0);
        //}

        ///// <summary>
        /////A test for GetConfigValue
        /////</summary>
        //[TestMethod()]
        //public void GetConfigValueTest()
        //{
        //    string configCode = string.Empty; // TODO: Initialize to an appropriate value
        //    string expected = string.Empty; // TODO: Initialize to an appropriate value
        //    string actual;
        //    actual = LoyaltyDoormanData.GetConfigValue(configCode);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}

        /// <summary>
        ///A test for GetDoormanDetail
        ///</summary>
        //[TestMethod()]
        //public void GetDoormanDetailTest()
        //{
        //    long doormanID = 0; // TODO: Initialize to an appropriate value
        //    List<DoormanLocation> expected = null; // TODO: Initialize to an appropriate value
        //    List<DoormanLocation> actual;
        //    actual = LoyaltyDoormanData.GetDoormanDetail(doormanID);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}

        ///// <summary>
        /////A test for GetPlayerInfo
        /////</summary>
        //[TestMethod()]
        //public void GetPlayerInfoTest()
        //{
        //    string universalPlayerID = string.Empty; // TODO: Initialize to an appropriate value
        //    long doormanID = 0; // TODO: Initialize to an appropriate value
        //    PlayerInfoResponse expected = null; // TODO: Initialize to an appropriate value
        //    PlayerInfoResponse actual;
        //    actual = LoyaltyDoormanData.GetPlayerInfo(universalPlayerID, doormanID);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}

        ///// <summary>
        /////A test for IsRegisteredClient
        /////</summary>
        //[TestMethod()]
        //public void IsRegisteredClientTest()
        //{
        //    LoyaltyDoormanData target = new LoyaltyDoormanData(); // TODO: Initialize to an appropriate value
        //    bool expected = false; // TODO: Initialize to an appropriate value
        //    bool actual;
        //    actual = target.IsRegisteredClient();
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}

        ///// <summary>
        /////A test for LogMessage
        /////</summary>
        //[TestMethod()]
        //public void LogMessageTest()
        //{
        //    LogLevel logLevel = new LogLevel(); // TODO: Initialize to an appropriate value
        //    string message = string.Empty; // TODO: Initialize to an appropriate value
        //    long playerID = 0;
        //    long doormanID = 0;
        //    bool expected = false; // TODO: Initialize to an appropriate value
        //    bool actual;
        //    LoyaltyDoormanData.LogMessage(logLevel, message, playerID, doormanID);
        //}

        /// <summary>
        ///A test for Login
        ///</summary>
        //[TestMethod()]
        //public void LoginTest()
        //{
        //    string userName = string.Empty; // TODO: Initialize to an appropriate value
        //    string password = string.Empty; // TODO: Initialize to an appropriate value
        //    string domain = string.Empty; // TODO: Initialize to an appropriate value
        //    long locationID = 0; // TODO: Initialize to an appropriate value
        //    LoginResponse expected = null; // TODO: Initialize to an appropriate value
        //    LoginResponse actual;
        //    actual = LoyaltyDoormanData.Login(userName, password, domain, locationID);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}

        ///// <summary>
        /////A test for RedeemDoormanEntry
        /////</summary>
        //[TestMethod()]
        //public void RedeemDoormanEntryTest()
        //{
        //    RedeemRequest redeemRequest = null; // TODO: Initialize to an appropriate value
        //    RedeemResponse expected = null; // TODO: Initialize to an appropriate value
        //    RedeemResponse actual;
        //    actual = LoyaltyDoormanData.RedeemDoormanEntry(redeemRequest);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}
        /// <summary>
        ///A test for RedeemDoormanEntry
        ///</summary>
        //[TestMethod()]
        //public void RedeemDoormanEntryTest()
        //{
        //    RedeemRequest redeemRequest = null; // TODO: Initialize to an appropriate value
        //    RedeemResponse expected = null; // TODO: Initialize to an appropriate value
        //    RedeemResponse actual;
        //    actual = LoyaltyDoormanData.RedeemDoormanEntry(redeemRequest);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}
    }
}

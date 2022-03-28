using HA.HALo.Lounge.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using HA.HALo.Lounge.Common.Entity;
using System.Collections.Generic;

namespace HA.Test.HALo.Lounge.Data
{


    /// <summary>
    ///This is a test class for HALoLoungeDataTest and is intended
    ///to contain all HALoLoungeDataTest Unit Tests
    ///</summary>
    [TestClass()]
    public class HALoLoungeDataTest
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


        ///// <summary>
        /////A test for HALoLoungeData Constructor
        /////</summary>
        //[TestMethod()]
        //public void HALoLoungeDataConstructorTest()
        //{
        //    HALoLoungeData target = new HALoLoungeData();
        //    Assert.IsNotNull(target);
        //}

        ///// <summary>
        /////A test for GetApplicationData
        /////</summary>
        //[TestMethod()]
        //public void GetApplicationDataTest()
        //{
        //    var actual = HALoLoungeData.GetApplicationData();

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
        //    actual = HALoLoungeData.GetConfigValue(configCode);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}

        /// <summary>
        ///A test for GetLoungeDetail
        ///</summary>
        //[TestMethod()]
        //public void GetLoungeDetailTest()
        //{
        //    long loungeID = 0; // TODO: Initialize to an appropriate value
        //    List<LoungeLocation> expected = null; // TODO: Initialize to an appropriate value
        //    List<LoungeLocation> actual;
        //    actual = HALoLoungeData.GetLoungeDetail(loungeID);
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
        //    long loungeID = 0; // TODO: Initialize to an appropriate value
        //    PlayerInfoResponse expected = null; // TODO: Initialize to an appropriate value
        //    PlayerInfoResponse actual;
        //    actual = HALoLoungeData.GetPlayerInfo(universalPlayerID, loungeID);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}

        ///// <summary>
        /////A test for IsRegisteredClient
        /////</summary>
        //[TestMethod()]
        //public void IsRegisteredClientTest()
        //{
        //    HALoLoungeData target = new HALoLoungeData(); // TODO: Initialize to an appropriate value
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
        //    long loungeID = 0;
        //    bool expected = false; // TODO: Initialize to an appropriate value
        //    bool actual;
        //    HALoLoungeData.LogMessage(logLevel, message, playerID, loungeID);
        //}

        /// <summary>
        ///A test for Login
        ///</summary>
        //[TestMethod()]
        //public void LoginTest()
        //{
        //    string UserName = string.Empty; // TODO: Initialize to an appropriate value
        //    string Password = string.Empty; // TODO: Initialize to an appropriate value
        //    string Domain = string.Empty; // TODO: Initialize to an appropriate value
        //    long LocationID = 0; // TODO: Initialize to an appropriate value
        //    LoginResponse expected = null; // TODO: Initialize to an appropriate value
        //    LoginResponse actual;
        //    actual = HALoLoungeData.Login(UserName, Password, Domain, LocationID);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}

        ///// <summary>
        /////A test for RedeemLoungeEntry
        /////</summary>
        //[TestMethod()]
        //public void RedeemLoungeEntryTest()
        //{
        //    RedeemRequest redeemRequest = null; // TODO: Initialize to an appropriate value
        //    RedeemResponse expected = null; // TODO: Initialize to an appropriate value
        //    RedeemResponse actual;
        //    actual = HALoLoungeData.RedeemLoungeEntry(redeemRequest);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}
        /// <summary>
        ///A test for RedeemLoungeEntry
        ///</summary>
        //[TestMethod()]
        //public void RedeemLoungeEntryTest()
        //{
        //    RedeemRequest redeemRequest = null; // TODO: Initialize to an appropriate value
        //    RedeemResponse expected = null; // TODO: Initialize to an appropriate value
        //    RedeemResponse actual;
        //    actual = HALoLoungeData.RedeemLoungeEntry(redeemRequest);
        //    Assert.AreEqual(expected, actual);
        //    Assert.Inconclusive("Verify the correctness of this test method.");
        //}
    }
}

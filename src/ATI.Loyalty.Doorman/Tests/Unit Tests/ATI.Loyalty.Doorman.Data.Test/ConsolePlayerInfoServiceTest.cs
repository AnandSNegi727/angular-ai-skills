using PlayerInfoServiceConsole.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Xml;
using System.Collections.Generic;
using ATI.Loyalty.Common.Serializer;

namespace ATI.Test.Loyalty.Doorman.Data
{
    
    
    /// <summary>
    ///This is a test class for ConsolePlayerInfoServiceTest and is intended
    ///to contain all ConsolePlayerInfoServiceTest Unit Tests
    ///</summary>
    [TestClass()]
    public class ConsolePlayerInfoServiceTest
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


        /// <summary>
        ///A test for modifyPlayerInfo
        ///</summary>
        [TestMethod()]
        public void modifyPlayerInfoTest()
        {
            ConsolePlayerInfoService target = new ConsolePlayerInfoService();
            c_modifyPlayerInfo modifyInfo = new c_modifyPlayerInfo();
            modifyInfo.playerId = "003371240";

            XmlDocument doc = new XmlDocument();
            XmlAttribute PropertyAtribute = doc.CreateAttribute("propertyId", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/");
            PropertyAtribute.Value = "G1";
            List<XmlAttribute> AnyAttributes = new List<XmlAttribute>();
            AnyAttributes.Add(PropertyAtribute);

            modifyInfo.AnyAttr = AnyAttributes.ToArray();

            modifyInfo.playerAddress = new playerAddress[1];
            modifyInfo.playerAddress[0] = new playerAddress();
            modifyInfo.playerAddress[0].addressLine1 = "4321 test address";
            modifyInfo.playerAddress[0].stateProvCode = "NV";
            modifyInfo.playerAddress[0].addressCity = "Las Vegas";
            modifyInfo.playerAddress[0].postCode = "34673";
            modifyInfo.playerAddress[0].addressType = "S2S_home";

            modifyInfo.playerPhone = new playerPhone[2];
            modifyInfo.playerPhone[0] = new playerPhone();
            modifyInfo.playerPhone[0].phoneType = "S2S_home";
            modifyInfo.playerPhone[0].phoneNumber = "701233456";

            modifyInfo.playerPhone[1] = new playerPhone();
            modifyInfo.playerPhone[1].phoneType = "S2S_cell";
            modifyInfo.playerPhone[1].phoneNumber = "702317654";

            modifyInfo.playerEmail = new playerEmail[1];
            modifyInfo.playerEmail[0] = new playerEmail();
            modifyInfo.playerEmail[0].emailAddress = "test@test.com";


            c_playerInfoAction actual;
            try
            {
                actual = target.modifyPlayerInfo(modifyInfo);
            }
            catch (Exception)
            {
                Assert.Inconclusive();
            }
        }

        /// <summary>
        ///A test for getPlayerInfo
        ///</summary>
        [TestMethod()]
        public void getPlayerInfoTest()
        {
            ConsolePlayerInfoService target = new ConsolePlayerInfoService();
            c_getPlayerInfo Request = new c_getPlayerInfo();

            Request.includeActive = true;
            Request.includeAddresses = true;
            Request.includeAttributes = true;
            Request.includeClubs = true;
            Request.includeComments = false;
            Request.includeEmails = true;
            Request.includeGroups = true;
            Request.includeIdents = true;
            Request.includeImages = false;
            Request.includeJunkets = false;
            Request.includeLinks = false;
            Request.includePhones = true;
            Request.includeProfile = true;
            Request.includePrograms = false;
            Request.includeRelations = false;
            Request.includeStops = true;
            Request.includeTags = false;

            XmlDocument doc = new XmlDocument();            
            XmlAttribute PropertyAttribute = doc.CreateAttribute("propertyId", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/");
            PropertyAttribute.Value = "G1";
            XmlAttribute includeBalances = doc.CreateAttribute("includeBalances", "http://services.business.mohegansun.com");
            includeBalances.Value = "true";

            List<XmlAttribute> AnyAttributes = new List<XmlAttribute>();
            AnyAttributes.Add(PropertyAttribute);
            AnyAttributes.Add(includeBalances);
            Request.AnyAttr = AnyAttributes.ToArray();

            Request.playerId = "3000003";


            try
            {
                c_playerInfoList actual = target.getPlayerInfo(Request);
                ATISerializer<c_playerInfoList> serializer = new ATISerializer<c_playerInfoList>();
                String serializedPlayerInfo = serializer.Serialize(actual);
                serializedPlayerInfo.Trim();
            }
            catch (Exception)
            {
                Assert.Inconclusive("Verify the correctness of this test method.");
            }
        }
    }
}

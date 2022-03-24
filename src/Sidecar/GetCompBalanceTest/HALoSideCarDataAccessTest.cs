using HALo.SideCar.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using HALo.SideCar.Entity;
using System.Collections.Generic;

namespace GetCompBalanceTest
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
            Boolean includeCompBalanceLocally = HALoSideCarDataAccess_Accessor.GetIncludeCompBalanceLocally();
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(false, includeCompBalanceLocally);
            /*
            string playerId = string.Empty; // TODO: Initialize to an appropriate value
            Decimal expected = new Decimal(); // TODO: Initialize to an appropriate value
            Decimal actual;
            actual = HALoSideCarDataAccess_Accessor.GetCompBalance(playerId);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
            */
        }

        /// <summary>
        ///A test for getAccountInfo
        ///</summary>
        [TestMethod()]
        public void getAccountInfoTest()
        {
            string PlayerId = "6499280";
            string UniversalPlayerId = "A2004791251"; 
            AccountDetailsInfo actual;
            actual = HALoSideCarDataAccess.getAccountInfo(PlayerId, UniversalPlayerId);
//            Assert.AreEqual(expected, actual);
//            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for InsertTierPointDetails
        ///</summary>
        [TestMethod()]
        public void InsertTierPointDetailsTest()
        {
            // Set up the objStatus object
            StatusPointInfo objStatus = new StatusPointInfo();
            objStatus.TierPoint = 300;
            objStatus.CreatedBy = "lmetest";
            objStatus.UpdatedBy = "lmetest";
            objStatus.PlayerID = 434150;
            // Temporarily set to false to avoid accidental infinite loop
            // Set a breakpoint inside the block before setting to true
            // to allow you to quickly increment the tier points.
            while (true)
            {
                // Set up test
                bool expected = true;
                bool actual = HALoSideCarDataAccess.InsertTierPointDetails(objStatus);

                // Run asserts
                Assert.AreEqual(expected, actual);
            }
        }


        /// <summary>
        ///A test for GetCompBalance
        ///</summary>
        [TestMethod()]
        public void GetBucketDisplayName()
        {

            var actual = HALoSideCarDataAccess_Accessor.GetBucketDisplayName();
            Assert.AreEqual(actual.Count, 3);
        }

        /// <summary>
        ///A test for ADGroupAdjustmentTransactionLimitValidate
        ///</summary>
        [TestMethod()]
        public void ADGroupAdjustmentTransactionLimitValidateChoiceCreditTest()
        {
            Decimal amount;
            bool expected;
            
            TransactionLimitValidate tlv;
            
            long bucketTypeId = 5; //choice credit
            string adGroupIDs = "1";

            amount = 200;
            expected = true;
            tlv = HALoSideCarDataAccess.ADGroupAdjustmentTransactionLimitValidate(bucketTypeId, amount, adGroupIDs);
            Assert.AreEqual(expected, tlv.allowed);

            amount = 200.01M;
            expected = false;
            tlv = HALoSideCarDataAccess.ADGroupAdjustmentTransactionLimitValidate(bucketTypeId, amount, adGroupIDs);
            Assert.AreEqual(expected, tlv.allowed);

            amount = -200.01M;
            expected = true;
            tlv = HALoSideCarDataAccess.ADGroupAdjustmentTransactionLimitValidate(bucketTypeId, amount, adGroupIDs);
            Assert.AreEqual(expected, tlv.allowed);
        }

        /// <summary>
        ///A test for ADGroupAdjustmentTransactionLimitValidate
        ///</summary>
        [TestMethod()]
        public void ADGroupAdjustmentTransactionLimitValidateCompTest()
        {
            Decimal amount;
            bool expected;
            
            TransactionLimitValidate tlv;

            long bucketTypeId = 3; //comp
            string adGroupIDs = "1";

            amount = 100;
            expected = true;
            tlv = HALoSideCarDataAccess.ADGroupAdjustmentTransactionLimitValidate(bucketTypeId, amount, adGroupIDs);
            Assert.AreEqual(expected, tlv.allowed);

            amount = 100.01M;
            expected = false;
            tlv = HALoSideCarDataAccess.ADGroupAdjustmentTransactionLimitValidate(bucketTypeId, amount, adGroupIDs);
            Assert.AreEqual(expected, tlv.allowed);

            amount = -100.01M;
            expected = true;
            tlv = HALoSideCarDataAccess.ADGroupAdjustmentTransactionLimitValidate(bucketTypeId, amount, adGroupIDs);
            Assert.AreEqual(expected, tlv.allowed);
        }

        /// <summary>
        ///A test for ADGroupAdjustmentTransactionLimitValidate
        ///</summary>
        [TestMethod()]
        public void ADGroupAdjustmentTransactionLimitValidateTierPointTest()
        {
            Decimal amount;
            bool expected;
            
            TransactionLimitValidate tlv;

            long bucketTypeId = 1; //tier point
            string adGroupIDs = "1";

            amount = 300;
            expected = true;
            tlv = HALoSideCarDataAccess.ADGroupAdjustmentTransactionLimitValidate(bucketTypeId, amount, adGroupIDs);
            Assert.AreEqual(expected, tlv.allowed);

            amount = 300.01M;
            expected = false;
            tlv = HALoSideCarDataAccess.ADGroupAdjustmentTransactionLimitValidate(bucketTypeId, amount, adGroupIDs);
            Assert.AreEqual(expected, tlv.allowed);

            amount = -300.01M;
            expected = true;
            tlv = HALoSideCarDataAccess.ADGroupAdjustmentTransactionLimitValidate(bucketTypeId, amount, adGroupIDs);
            Assert.AreEqual(expected, tlv.allowed);
        }

        /// <summary>
        ///A test for ADGroupMaxTierAdjustmentAvailableTiers
        ///</summary>
        [TestMethod()]
        public void ADGroupMaxTierAdjustmentAvailableTiersTest()
        {
            string adGroupIDs = "1";

            List<TierInfo> expected = new List<TierInfo>()
            {
                new TierInfo() { TierId = 1, TierName = "Choice", SortOrder = 10 },
                new TierInfo() { TierId = 2, TierName = "Advantage", SortOrder = 20 },
                new TierInfo() { TierId = 3, TierName = "Preferred", SortOrder = 30 },
                new TierInfo() { TierId = 4, TierName = "Elite", SortOrder = 40 }
            }; 

            List<TierInfo> actual;
            actual = HALoSideCarDataAccess.ADGroupMaxTierAdjustmentAvailableTiers(adGroupIDs);

            Assert.AreEqual(expected[0].TierId, actual[0].TierId);
            Assert.AreEqual(expected[1].TierId, actual[1].TierId);
            Assert.AreEqual(expected[2].TierId, actual[2].TierId);
            Assert.AreEqual(expected[3].TierId, actual[3].TierId);

            Assert.AreEqual(expected[0].TierName, actual[0].TierName);
            Assert.AreEqual(expected[1].TierName, actual[1].TierName);
            Assert.AreEqual(expected[2].TierName, actual[2].TierName);
            Assert.AreEqual(expected[3].TierName, actual[3].TierName);

            Assert.AreEqual(expected[0].SortOrder, actual[0].SortOrder);
            Assert.AreEqual(expected[1].SortOrder, actual[1].SortOrder);
            Assert.AreEqual(expected[2].SortOrder, actual[2].SortOrder);
            Assert.AreEqual(expected[3].SortOrder, actual[3].SortOrder);
        }

        /// <summary>
        ///A test for getDefaultCommentExpiration
        ///</summary>
        [TestMethod()]
        public void getDefaultCommentExpirationTest()
        {
            int expected = 365; 
            int actual;
            actual = HALoSideCarDataAccess.getDefaultCommentExpiration();
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        ///A test for GetOverrideTypes
        ///</summary>
        [TestMethod()]
        public void GetOverrideTypesTest()
        {
            List<OverrideTypeInfo> expected = new List<OverrideTypeInfo>() {
                new OverrideTypeInfo() {
                    OverrideTypeId = 1,
                    OverrideType = "Tier Point Adjustment"
                },
                new OverrideTypeInfo() {
                    OverrideTypeId = 2,
                    OverrideType = "Tier Adjustment"
                },
                new OverrideTypeInfo() {
                    OverrideTypeId = 3,
                    OverrideType = "Comp Point Adjustment"
                },
                new OverrideTypeInfo() {
                    OverrideTypeId = 4,
                    OverrideType = "Issue Comp"
                },
                new OverrideTypeInfo() {
                    OverrideTypeId = 5,
                    OverrideType = "Choice Credit Adjustment"
                },
                new OverrideTypeInfo() {
                    OverrideTypeId = 6,
                    OverrideType = "Link Player"
                },
                new OverrideTypeInfo() {
                    OverrideTypeId = 7,
                    OverrideType = "Unlink Player"
                },
                new OverrideTypeInfo() {
                    OverrideTypeId = 8,
                    OverrideType = "Redeem Choice Credit"
                },
                new OverrideTypeInfo() {
                    OverrideTypeId = 9,
                    OverrideType = "Reset Tier"
                }
            };
            List<OverrideTypeInfo> actual;
            actual = HALoSideCarDataAccess.GetOverrideTypes();

            Assert.AreEqual(expected.Count, actual.Count);

            Assert.AreEqual(expected[0].OverrideTypeId, actual[0].OverrideTypeId);
            Assert.AreEqual(expected[0].OverrideType, actual[0].OverrideType);

            Assert.AreEqual(expected[1].OverrideTypeId, actual[1].OverrideTypeId);
            Assert.AreEqual(expected[1].OverrideType, actual[1].OverrideType);

            Assert.AreEqual(expected[2].OverrideTypeId, actual[2].OverrideTypeId);
            Assert.AreEqual(expected[2].OverrideType, actual[2].OverrideType);

            Assert.AreEqual(expected[3].OverrideTypeId, actual[3].OverrideTypeId);
            Assert.AreEqual(expected[3].OverrideType, actual[3].OverrideType);
        
            Assert.AreEqual(expected[4].OverrideTypeId, actual[4].OverrideTypeId);
            Assert.AreEqual(expected[4].OverrideType, actual[4].OverrideType);

            Assert.AreEqual(expected[5].OverrideTypeId, actual[5].OverrideTypeId);
            Assert.AreEqual(expected[5].OverrideType, actual[5].OverrideType);

            Assert.AreEqual(expected[6].OverrideTypeId, actual[6].OverrideTypeId);
            Assert.AreEqual(expected[6].OverrideType, actual[6].OverrideType);

            Assert.AreEqual(expected[7].OverrideTypeId, actual[7].OverrideTypeId);
            Assert.AreEqual(expected[7].OverrideType, actual[7].OverrideType);

            Assert.AreEqual(expected[8].OverrideTypeId, actual[8].OverrideTypeId);
            Assert.AreEqual(expected[8].OverrideType, actual[8].OverrideType);

        }
    }
}

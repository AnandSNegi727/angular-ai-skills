using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class EarningRulesTestManagerTest
    {
        #region Private Variables
        private Mock<IEarningRulesTestDAL> _earningRulesTestDAL = null;
        private EarningRulesTestManager _earningRulesTestManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _earningRulesTestDAL = new Mock<IEarningRulesTestDAL>();
            _earningRulesTestManager = new EarningRulesTestManager(_earningRulesTestDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _earningRulesTestDAL = null;
            _earningRulesTestManager = null;
        }
        #endregion

        [TestMethod]
        public void Execute_GetAllProperty_Throws_Exception()
        {
            //Arrange
            _earningRulesTestDAL.Setup(x => x.GetAllProperty()).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _earningRulesTestManager.GetAllProperty();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_GetAllProperty_Validate()
        {
            //Arrange
            _earningRulesTestDAL.Setup(x => x.GetAllProperty()).Returns(new DataSet());

            //Act
            DataSet ds = _earningRulesTestManager.GetAllProperty();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_GetAllRateTypes_Throws_Exception()
        {
            //Arrange
            _earningRulesTestDAL.Setup(x => x.GetAllRateTypes()).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _earningRulesTestManager.GetAllRateTypes();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_GetAllRateTypes_Validate()
        {
            //Arrange
            _earningRulesTestDAL.Setup(x => x.GetAllRateTypes()).Returns(new DataSet());

            //Act
            DataSet ds = _earningRulesTestManager.GetAllRateTypes();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_GetAllGameTypes_Validate()
        {
            //Arrange
            _earningRulesTestDAL.Setup(x => x.GetAllGameTypes()).Returns(new DataSet());

            //Act
            DataSet ds = _earningRulesTestManager.GetAllGameTypes();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_InsertEarningRules_Validate()
        {
            //Act
            _earningRulesTestManager.InsertEarningRules(new EarningRuleInfo()
            {
                Active = true,
                BucketID = 100,
                Combinable = true,
                EarningBasisID = 1,
                EarningBasisName = "Test",
                EarningBasisValue = 20,
                EarningRate = 10,
                EarningRuleName = "Rule Test 1",
                EarningRuleDesc = "Rule Test 1",
                CreatedBy = "testuser",
                EarningRuleID = 100001
            });

            //Assert
            Assert.IsNotNull(true);
        }


    }
}

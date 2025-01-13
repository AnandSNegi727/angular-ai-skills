using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.WebApp.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class EarningRulesBucketManagerTest
    {
        #region Private Variables
        private Mock<IEarningRulesBucketDAL> _earningRulesBucketDAL = null;
        private EarningRulesBucketManager _earningRulesBucketManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _earningRulesBucketDAL = new Mock<IEarningRulesBucketDAL>();
            _earningRulesBucketManager = new EarningRulesBucketManager(_earningRulesBucketDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _earningRulesBucketDAL = null;
            _earningRulesBucketManager = null;
        }
        #endregion

        [TestMethod]
        public void Execute_GetEarningRules_Throws_Exception()
        {
            //Arrange
            _earningRulesBucketDAL.Setup(x => x.GetEarningRules()).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _earningRulesBucketManager.GetEarningRules();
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
        public void Execute_GetEarningRules_Validate()
        {
            //Arrange
            _earningRulesBucketDAL.Setup(x => x.GetEarningRules()).Returns(new DataSet());

            //Act
            DataSet ds = _earningRulesBucketManager.GetEarningRules();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_GetSpecificEarningRules_Throws_Exception()
        {
            //Arrange
            _earningRulesBucketDAL.Setup(x => x.GetSpecificEarningRules(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _earningRulesBucketManager.GetSpecificEarningRules(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual(".Net SqlClient Data Provider", ex.Source);
                Assert.AreEqual("System.Data.SqlClient.SqlException", ex.GetType().ToString());
            }
        }

        [TestMethod]        
        public void Execute_GetSpecificEarningRules_Validate()
        {
            //Arrange
            _earningRulesBucketDAL.Setup(x => x.GetSpecificEarningRules(It.IsAny<long>())).Returns(new DataSet());

            //Act
            DataSet ds = null;
            try
            {
                ds = _earningRulesBucketManager.GetSpecificEarningRules(1);
            }
            catch (Exception)
            {
                //Assert
                Assert.AreEqual(null, ds);                
            }
        }
    }
}

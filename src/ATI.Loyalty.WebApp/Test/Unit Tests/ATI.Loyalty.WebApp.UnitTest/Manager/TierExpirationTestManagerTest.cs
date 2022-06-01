using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class TierExpirationTestManagerTest
    {

        #region Private Variables

        private Mock<ITierExpirationTestDAL> _dbop = null;

        private TierExpirationTestManager _tierExpirationTestmanager = null;
        #endregion
        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _tierExpirationTestmanager = new TierExpirationTestManager();
            _dbop = new Mock<ITierExpirationTestDAL>();
        }

        #endregion
        [TestMethod]
        public void InsertTierExpirationRules_Returns_true()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertTierExpirationRules(It.IsAny<TierExpirationRuleInfo>())).Returns(true);
            _tierExpirationTestmanager = new TierExpirationTestManager(_dbop.Object);

            //Act
            bool result = false;
            result = _tierExpirationTestmanager.InsertTierExpirationRules(new TierExpirationRuleInfo { });

            //Assert
            Assert.AreEqual(true, result);

        }

        [TestMethod]
        public void InsertTierExpirationRules_Throws_SystemException_Error()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertTierExpirationRules(It.IsAny<TierExpirationRuleInfo>())).Throws(new Exception { });
            _tierExpirationTestmanager = new TierExpirationTestManager(_dbop.Object);

            //Act
            bool result = false;
            try
            {
                result = _tierExpirationTestmanager.InsertTierExpirationRules(new TierExpirationRuleInfo { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }

        }

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dbop = null;
            _tierExpirationTestmanager = null;
        }
        #endregion
    }
}

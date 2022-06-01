using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared.Entity;

namespace UnitTests
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class ExpirationRuleTestManagerTest
    {

        #region Private variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<IExpirationRuleTestDAL> _dbop = null;
        private Mock<IExpirationDAL> _dal = null;

        /// <summary>
        /// The expiration rule test manager
        /// </summary>
        private ExpirationRuleTestManager _expirationRuleTestManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _expirationRuleTestManager = new ExpirationRuleTestManager();
            _dbop = new Mock<IExpirationRuleTestDAL>();
            _dal = new Mock<IExpirationDAL>();
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the insert expiration rules runs with no error.
        /// </summary>
        [TestMethod]
        public void Execute_InsertExpirationRules_Runs_With_NoError()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertExpirationRules(It.IsAny<ExpirationRuleInfo>()));
            _expirationRuleTestManager = new ExpirationRuleTestManager(_dbop.Object);
            //Act
            _expirationRuleTestManager.InsertExpirationRules(new ExpirationRuleInfo { });
            //Assert
            _dbop.Verify(fake => fake.InsertExpirationRules(It.IsAny<ExpirationRuleInfo>()), Times.Once);

        }


        /// <summary>
        /// Executes the insert expiration rules throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_InsertExpirationRules_Throws_SystemException_Error()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertExpirationRules(It.IsAny<ExpirationRuleInfo>())).Throws(new Exception { });
            _expirationRuleTestManager = new ExpirationRuleTestManager(_dbop.Object);

            try
            {
                //Act
                _expirationRuleTestManager.InsertExpirationRules(new ExpirationRuleInfo { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get expiration date returns dataset.
        /// </summary>
        [TestMethod]
        public void Execute_GetExpirationDate_Returns_Dataset()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetExpirationDate(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(new DataSet { });
            _expirationRuleTestManager = new ExpirationRuleTestManager(_dbop.Object);
            //Act

            DataSet result = _expirationRuleTestManager.GetExpirationDate(0, 0, 0, true, true, true, true, true, true, true, true, true, true);
            //Assert

            Assert.AreEqual(0, result.Tables.Count);
            Assert.AreNotEqual(null, result);
        }


        /// <summary>
        /// Executes the get expiration date throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_GetExpirationDate_Throws_SystemException_Error()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetExpirationDate(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(new DataSet { });
            _expirationRuleTestManager = new ExpirationRuleTestManager(_dbop.Object);


            DataSet result = null;
            try
            {
                //Act
                result = _expirationRuleTestManager.GetExpirationDate(0, 0, 0, true, true, true, true, true, true, true, true, true, true);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }

        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dbop = null;
            _expirationRuleTestManager = null;
        }
        #endregion
    }
}

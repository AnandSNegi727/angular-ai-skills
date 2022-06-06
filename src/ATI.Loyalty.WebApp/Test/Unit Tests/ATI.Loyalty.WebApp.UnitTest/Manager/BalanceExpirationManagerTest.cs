using Ati.Buckets.Models.BO;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using ATI.Loyalty.Rewards.DAL;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class BalanceExpirationManagerTest
    {
        #region Private Variables
        private Mock<IBalanceExpirationDAL> _balanceExpirationDAL;
        private LogDAL _logDAL;
        private BalanceExpirationManager _balanceExpirationManager;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _logDAL = new LogDAL();
            _balanceExpirationDAL = new Mock<IBalanceExpirationDAL>();
            _balanceExpirationManager = new BalanceExpirationManager();
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _balanceExpirationDAL = null;
            _logDAL = null;
            _balanceExpirationManager = null;
        }
        #endregion

        [TestMethod]
        public void Execute_ApplyExceptions_ValidData()
        {
            //Act
            var actual = _balanceExpirationManager.ApplyExceptions(new BalanceExpiration() { DisplayName = "Test", InterFaceId = 1, PlayerId = 1, PropertyId = 1, UserId = 1 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
            Assert.IsInstanceOfType(actual, typeof(int));
        }

        [TestMethod]
        public void Execute_GetExceptions_ValidData()
        {
            //Act
            var actual = _balanceExpirationManager.GetExceptions(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }
    }
}

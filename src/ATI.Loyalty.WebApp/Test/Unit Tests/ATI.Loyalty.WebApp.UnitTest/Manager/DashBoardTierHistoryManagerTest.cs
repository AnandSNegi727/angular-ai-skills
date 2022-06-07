using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class DashBoardTierHistoryManagerTest
    {
        #region Private Variables
        private Mock<IDashboardTierHistoryDAL> _dashboardTierHistoryDAL = null;
        private DashBoardTierHistoryManager _dashBoardTierHistoryManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dashboardTierHistoryDAL = new Mock<IDashboardTierHistoryDAL>();
            _dashBoardTierHistoryManager = new DashBoardTierHistoryManager(_dashboardTierHistoryDAL.Object);
        }
        #endregion

        [TestMethod]
        public void Execute_GetTierHistory_Throws_Exception()
        {
            //Arrange
            _dashboardTierHistoryDAL.Setup(x => x.GetTierHistory(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
           List<TierHistory> ds = null;
            try
            {
                ds = _dashBoardTierHistoryManager.GetTierHistory(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get dap property list when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetTierHistory_When_ValidData()
        {
            //Arrange
            _dashboardTierHistoryDAL.Setup(x => x.GetTierHistory(It.IsAny<long>())).Returns(new List<TierHistory>());

            //Act
            var actual = _dashBoardTierHistoryManager.GetTierHistory(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Capacity);
        }


        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dashboardTierHistoryDAL = null;
            _dashBoardTierHistoryManager = null;
        }
        #endregion
    }
}

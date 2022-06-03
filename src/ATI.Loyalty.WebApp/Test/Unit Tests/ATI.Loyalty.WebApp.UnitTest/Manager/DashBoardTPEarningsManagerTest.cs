using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.WebApp.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class DashBoardTPEarningsManagerTest
    {
        #region Private Variables
        private Mock<IDashboardTPEarningDAL> _dashboardTPEarningDAL = null;
        private Mock<IBalanceDAL> _balanceDAL = null;
        private DashBoardTPEarningsManager _dashBoardTPEarningsManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dashboardTPEarningDAL = new Mock<IDashboardTPEarningDAL>();
            _balanceDAL = new Mock<IBalanceDAL>();
            _dashBoardTPEarningsManager = new DashBoardTPEarningsManager(_dashboardTPEarningDAL.Object, _balanceDAL.Object);
        }
        #endregion

        [TestMethod]
        public void Execute_GetDashBoardTierPointRatingsTablesGamesGetById_Throws_Exception()
        {
            //Arrange
            _dashboardTPEarningDAL.Setup(x => x.GetDashBoardTierPointRatingsTablesGamesGetById(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardTPEarningsManager.GetDashBoardTierPointRatingsTablesGamesGetById(1);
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
        public void Execute_GetDashBoardTierPointRatingsTablesGamesGetById_Validate()
        {
            //Arrange
            _dashboardTPEarningDAL.Setup(x => x.GetDashBoardTierPointRatingsTablesGamesGetById(It.IsAny<long>())).Returns(new DataSet());

            //Act
            DataSet ds = _dashBoardTPEarningsManager.GetDashBoardTierPointRatingsTablesGamesGetById(1);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_GetDashBoardRatingHotelGetById_Throws_Exception()
        {
            //Arrange
            _dashboardTPEarningDAL.Setup(x => x.GetDashBoardRatingHotelGetById(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardTPEarningsManager.GetDashBoardTierPointRatingsTablesGamesGetById(1);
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
        public void Execute_GetDashBoardRatingHotelGetById_Validate()
        {
            //Arrange
            _dashboardTPEarningDAL.Setup(x => x.GetDashBoardRatingHotelGetById(It.IsAny<long>())).Returns(new DataSet());

            //Act
            DataSet ds = _dashBoardTPEarningsManager.GetDashBoardRatingHotelGetById(1);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_GetDashBoardRatingParimutuelGetById_Throws_Exception()
        {
            //Arrange
            _dashboardTPEarningDAL.Setup(x => x.GetDashBoardRatingParimutuelGetById(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardTPEarningsManager.GetDashBoardRatingParimutuelGetById(1);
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
        public void Execute_GetDashBoardRatingParimutuelGetById_Validate()
        {
            //Arrange
            _dashboardTPEarningDAL.Setup(x => x.GetDashBoardRatingParimutuelGetById(It.IsAny<long>())).Returns(new DataSet());

            //Act
            DataSet ds = _dashBoardTPEarningsManager.GetDashBoardRatingParimutuelGetById(1);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_GetDashBoardRatingOtherGetById_Throws_Exception()
        {
            //Arrange
            _dashboardTPEarningDAL.Setup(x => x.GetDashBoardRatingOtherGetById(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardTPEarningsManager.GetDashBoardRatingOtherGetById(1);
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
        public void Execute_GetDashBoardRatingOtherGetById_Validate()
        {
            //Arrange
            _dashboardTPEarningDAL.Setup(x => x.GetDashBoardRatingOtherGetById(It.IsAny<long>())).Returns(new DataSet());

            //Act
            DataSet ds = _dashBoardTPEarningsManager.GetDashBoardRatingOtherGetById(1);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_GetDashBoardTierPointRatingSlotGamesGetById_Throws_Exception()
        {
            //Arrange
            _dashboardTPEarningDAL.Setup(x => x.GetDashBoardTierPointRatingSlotGamesGetById(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardTPEarningsManager.GetDashBoardTierPointRatingSlotGamesGetById(1);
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
        public void Execute_GetDashBoardTierPointRatingSlotGamesGetById_Validate()
        {
            //Arrange
            _dashboardTPEarningDAL.Setup(x => x.GetDashBoardTierPointRatingSlotGamesGetById(It.IsAny<long>())).Returns(new DataSet());

            //Act
            DataSet ds = _dashBoardTPEarningsManager.GetDashBoardTierPointRatingSlotGamesGetById(1);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dashboardTPEarningDAL = null;
            _balanceDAL = null;
            _dashBoardTPEarningsManager = null;
        }
        #endregion
    }
}

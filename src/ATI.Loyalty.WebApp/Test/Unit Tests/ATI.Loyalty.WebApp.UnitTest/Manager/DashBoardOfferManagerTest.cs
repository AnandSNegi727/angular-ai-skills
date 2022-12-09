using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using BUSINESS.Manager;
using System.Collections.Generic;
using Entity;
using ATI.Loyalty.Common.Data;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class DashBoardOfferManagerTest
    {
        #region Private Variables
        private Mock<IDashboardOfferDAL> _dashboardOfferDAL = null;
        private DashBoardOfferManager _dashBoardOfferManager = null;
        private Mock<IConfigBucketDetailDAL> _configBucketDetailDAL = null;
        private Mock<IBalanceDAL> _balanceDAL = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dashboardOfferDAL = new Mock<IDashboardOfferDAL>();
            _configBucketDetailDAL = new Mock<IConfigBucketDetailDAL>();
            _balanceDAL = new Mock<IBalanceDAL>();
            _dashBoardOfferManager = new DashBoardOfferManager(_dashboardOfferDAL.Object, _configBucketDetailDAL.Object, _balanceDAL.Object);
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get offer when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetOffer_When_ValidData()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetOffer(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>())).Returns(new DataSet());

            //Act
            var actual = _dashBoardOfferManager.GetOffer(1, "test", "test", 1, 1, 1, string.Empty, null, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get offer throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetOffer_Throws_Exception()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetOffer(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardOfferManager.GetOffer(1, "test", "test", 1, 1, 1, string.Empty, null, null);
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
        public void Execute_GetDapPropertyList_When_ValidData()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetDapPropertyList(It.IsAny<long>(), It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _dashBoardOfferManager.GetDapPropertyList(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get dap property list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetDapPropertyList_Throws_Exception()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetDapPropertyList(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardOfferManager.GetDapPropertyList(1, 1);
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
        /// Executes the get offer reason when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferReason_When_ValidData()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetOfferReason()).Returns(new DataSet());

            //Act
            var actual = _dashBoardOfferManager.GetOfferReason();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get offer reason when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferReason_When_Throws_Exception()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetOfferReason()).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardOfferManager.GetOfferReason();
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
        /// Executes the get active offer master when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetActiveOfferMaster_When_ValidData()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetActiveOfferMaster(It.IsAny<bool?>())).Returns(new DataSet());

            //Act
            var actual = _dashBoardOfferManager.GetActiveOfferMaster();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get active offer master when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetActiveOfferMaster_When_Throws_Exception()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetActiveOfferMaster(It.IsAny<bool?>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardOfferManager.GetActiveOfferMaster();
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
        public void Execute_GetActiveOfferMaster_When_ValidData_NonPrivateOffer()
        {           
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("OfferId");
            dt.Columns.Add("offertypeid");
            dt.Columns.Add("offername");
            dt.Columns.Add("OfferCode");
            dt.Columns.Add("offertypename");
            dt.Columns.Add("AvailableStartDate");
            dt.Columns.Add("AvailableEndDate");
            dt.Columns.Add("IsPrivate");
            DataRow dr = dt.NewRow();
            dr["OfferId"] = "26";
            dr["offertypeid"] = "7";
            dr["offername"] = "Normaloffer";
            dr["OfferCode"] = "MCTTRDC8M";
            dr["offertypename"] = "Hotel";
            dr["AvailableStartDate"] = "2022-03-17 18:49:00.000";
            dr["AvailableEndDate"] = "2022-04-14 19:41:00.000";
            dr["IsPrivate"] = "0";
           
            dt.Rows.Add(dr);

            DataSet ds = new DataSet();
            ds.Tables.Add(dt);

            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetActiveOfferMaster(It.IsAny<bool?>())).Returns(ds);

            //Act
            var actual = _dashBoardOfferManager.GetActiveOfferMaster(false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables.Count);
            Assert.AreEqual("0", actual.Tables[0].Rows[0]["IsPrivate"].ToString());
        }

        [TestMethod]
        public void Execute_GetActiveOfferMaster_When_ValidData_AllOffer()
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("OfferId");
            dt.Columns.Add("offertypeid");
            dt.Columns.Add("offername");
            dt.Columns.Add("OfferCode");
            dt.Columns.Add("offertypename");
            dt.Columns.Add("AvailableStartDate");
            dt.Columns.Add("AvailableEndDate");
            dt.Columns.Add("IsPrivate");
            DataRow dr = dt.NewRow();
            dr["OfferId"] = "26";
            dr["offertypeid"] = "7";
            dr["offername"] = "Normaloffer";
            dr["OfferCode"] = "MCTTRDC8M";
            dr["offertypename"] = "Hotel";
            dr["AvailableStartDate"] = "2022-03-17 18:49:00.000";
            dr["AvailableEndDate"] = "2022-04-14 19:41:00.000";
            dr["IsPrivate"] = "0";

            dt.Rows.Add(dr);

            DataRow drNew = dt.NewRow();
            drNew["OfferId"] = "32";
            drNew["offertypeid"] = "7";
            drNew["offername"] = "Privateoffer";
            drNew["OfferCode"] = "MCTTRDY0G";
            drNew["offertypename"] = "Hotel";
            drNew["AvailableStartDate"] = "2022-03-17 18:49:00.000";
            drNew["AvailableEndDate"] = "2022-04-14 19:41:00.000";
            drNew["IsPrivate"] = "1";

            dt.Rows.Add(drNew);

            DataSet ds = new DataSet();
            ds.Tables.Add(dt);

            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetActiveOfferMaster(It.IsAny<bool?>())).Returns(ds);

            //Act
            var actual = _dashBoardOfferManager.GetActiveOfferMaster(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables.Count);
            Assert.AreEqual(2, actual.Tables[0].Rows.Count);
            Assert.AreEqual("0", actual.Tables[0].Rows[0]["IsPrivate"].ToString());
            Assert.AreEqual("1", actual.Tables[0].Rows[1]["IsPrivate"].ToString());
        }

        /// <summary>
        /// Executes the get not assigned offer when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetNotAssignedOffer_When_ValidData()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetNotAssignedOffer(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<bool?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>())).Returns(new List<MasterOffer>() { new MasterOffer() { OfferTypeName = OfferTypes.Bonusing.ToString() }, new MasterOffer() { OfferTypeName = "Food Offer" } });

            //Act
            var actual = _dashBoardOfferManager.GetNotAssignedOffer(1, "test", 1, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get not assigned offer when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetNotAssignedOffer_When_Throws_Exception()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetNotAssignedOffer(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<bool?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>())).Throws(new Exception("SQL Exception"));

            //Act
            List<MasterOffer> masterOffers = null;
            try
            {
                masterOffers = _dashBoardOfferManager.GetNotAssignedOffer(1, "test", 1, false);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, masterOffers);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get offer detail when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferDetail_When_ValidData()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetOfferDetail(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(new DataSet());

            //Act
            var actual = _dashBoardOfferManager.GetOfferDetail(1, 1, "test");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get offer detail when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferDetail_When_Throws_Exception()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetOfferDetail(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardOfferManager.GetOfferDetail(1, 1, "test");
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
        /// Executes the get offer exculsion when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferExculsion_When_ValidData()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetOfferExculsion(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _dashBoardOfferManager.GetOfferExculsion(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get offer exculsion when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferExculsion_When_Throws_Exception()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.GetOfferExculsion(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardOfferManager.GetOfferExculsion(1);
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
        /// Executes the assigned offer by barcode when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_AssignedOfferByBarcode_When_ValidData()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.AssignedOfferByBarcode(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(new DataSet());

            //Act
            var actual = _dashBoardOfferManager.AssignedOfferByBarcode("test", 1, "test", 1, "test",false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the assigned offer by barcode when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_AssignedOfferByBarcode_When_Throws_Exception()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.AssignedOfferByBarcode(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardOfferManager.AssignedOfferByBarcode("test", 1, "test", 1, "test",false);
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
        /// Executes the offer remove offer from player when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_Offer_RemoveOfferFromPlayer_When_ValidData()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.usp_UC_PL_Offer_RemoveOfferFromPlayer(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Returns(1);

            //Act
            var actual = _dashBoardOfferManager.usp_UC_PL_Offer_RemoveOfferFromPlayer(1, "test", 1, "test");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the offer remove offer from player when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_Offer_RemoveOfferFromPlayer_When_Throws_Exception()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.usp_UC_PL_Offer_RemoveOfferFromPlayer(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            try
            {
                int actual = _dashBoardOfferManager.usp_UC_PL_Offer_RemoveOfferFromPlayer(1, "test", 1, "test");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the void by offer master identifier when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_VoidByOfferMasterId_When_ValidData()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.usp_UC_PL_Offer_VoidByOfferMasterId(It.IsAny<long>())).Returns(1);

            //Act
            int actual = _dashBoardOfferManager.usp_UC_PL_Offer_VoidByOfferMasterId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the void by offer master identifier when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_VoidByOfferMasterId_When_Throws_Exception()
        {
            //Arrange
            _dashboardOfferDAL.Setup(x => x.usp_UC_PL_Offer_VoidByOfferMasterId(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            try
            {
                int actual = _dashBoardOfferManager.usp_UC_PL_Offer_VoidByOfferMasterId(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dashboardOfferDAL = null;
            _dashBoardOfferManager = null;
            _configBucketDetailDAL = null;
            _balanceDAL = null;
        }
        #endregion
    }
}
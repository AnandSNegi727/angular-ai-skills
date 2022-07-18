using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using Moq;
using System.Data;
using System.Collections.Generic;
using BUSINESS.ExtendedBucketModels;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class TripManagerTest
    {
        #region Private Variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<ITripDal> _tripDal = null;
        /// <summary>
        /// The configuration ad group manager
        /// </summary>
        private TripManager _tripManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _tripDal = new Mock<ITripDal>();
            _tripManager = new TripManager(_tripDal.Object);

        }

        #endregion

        #region Test Methods
        /// <summary>
        /// Executes the when get trips details returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripsDetails_Returns_ValidData()
        {
            //Arrange
            _tripDal.Setup(fake => fake.GetTripsDetails(It.IsAny<int>(), It.IsAny<string>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _tripManager.GetTripsDetails(0, string.Empty);
            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get trips details throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripsDetails_Throws_SystemException_Error()
        {
            //Arrange 
            _tripDal.Setup(fake => fake.GetTripsDetails(It.IsAny<int>(), It.IsAny<string>())).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _tripManager.GetTripsDetails(0, string.Empty);
            }

            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when get trip history returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripHistory_Returns_ValidData()
        {
            //Arrange
            _tripDal.Setup(fake => fake.USP_UC_PL_TripHistory_Trips(It.IsAny<long>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _tripManager.USP_UC_PL_TripHistory_Trips(0, null, null);

            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get trip history throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripHistory_Throws_SystemException_Error()
        {
            //Arrange 
            _tripDal.Setup(fake => fake.USP_UC_PL_TripHistory_Trips(It.IsAny<long>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>())).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _tripManager.USP_UC_PL_TripHistory_Trips(0, null, null);
            }
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when get trip history rating returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripHistory_Rating_Returns_ValidData()
        {
            //Arrange
            _tripDal.Setup(fake => fake.USP_UC_PL_TripHistory_TripRating(It.IsAny<long>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _tripManager.USP_UC_PL_TripHistory_TripRating(0);

            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get trip history rating throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripHistory_Rating_Throws_SystemException_Error()
        {
            //Arrange 
            _tripDal.Setup(fake => fake.USP_UC_PL_TripHistory_TripRating(It.IsAny<long>())).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _tripManager.USP_UC_PL_TripHistory_TripRating(0);
            }
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when get trip history rating list returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripHistory_RatingList_Returns_ValidData()
        {
            //Arrange
            _tripDal.Setup(fake => fake.USP_UC_PL_TripHistory_TripRatingList(It.IsAny<bool>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<List<Properties>>(), It.IsAny<List<RatingIds>>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _tripManager.USP_UC_PL_TripHistory_TripRatingList(true, 0, 0, 0, DateTime.Now,true, new List<Properties>(), new List<RatingIds>());

            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get trip history rating list throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripHistory_RatingList_Throws_SystemException_Error()
        {
            //Arrange 
            _tripDal.Setup(fake => fake.USP_UC_PL_TripHistory_TripRatingList(It.IsAny<bool>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<List<Properties>>(), It.IsAny<List<RatingIds>>())).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _tripManager.USP_UC_PL_TripHistory_TripRatingList(true, 0, 0, 0, DateTime.Now,true, new List<Properties>(), new List<RatingIds>());
            }
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when get trip history details returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripHistoryDetails_Returns_ValidData()
        {
            //Arrange
            var dt = new DataTable();
            _tripDal.Setup(fake => fake.GetTripHistoryDetails(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DataTable>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _tripManager.GetTripHistoryDetails(0, 0, DateTime.Now, DateTime.Now, 0, 0, dt);

            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get trip history details throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripHistoryDetails_Throws_SystemException_Error()
        {
            //Arrange 
            var dt = new DataTable();
            _tripDal.Setup(fake => fake.GetTripHistoryDetails(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DataTable>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _tripManager.GetTripHistoryDetails(0, 0, DateTime.Now, DateTime.Now, 0, 0, dt);
            }
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when get property by key returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPropertyByKey_Returns_ValidData()
        {
            //Arrange
            _tripDal.Setup(fake => fake.usp_UC_X_Property_GetByKey(It.IsAny<long>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _tripManager.usp_UC_X_Property_GetByKey(0);

            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get property by key throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPropertyByKey_Throws_SystemException_Error()
        {
            //Arrange 
            _tripDal.Setup(fake => fake.usp_UC_X_Property_GetByKey(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _tripManager.usp_UC_X_Property_GetByKey(0);
            }
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when get trip user data returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripUserData_Returns_ValidData()
        {
            //Arrange
            _tripDal.Setup(fake => fake.GetTripUserDataDisplay(It.IsAny<TripHistoryGetRequest>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _tripManager.GetTripUserDataDisplay(new TripHistoryGetRequest { PlayerID = 0, FromDate = DateTime.Now, ToDate = DateTime.Now, BucketIds = new List<BucketIds>(), PropertyIds = new List<PropertyIds>() });

            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get trip user data throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetTripUserData_Throws_SystemException_Error()
        {
            //Arrange 
            _tripDal.Setup(fake => fake.GetTripUserDataDisplay(It.IsAny<TripHistoryGetRequest>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _tripManager.GetTripUserDataDisplay(new TripHistoryGetRequest { PlayerID = 0, FromDate = DateTime.Now, ToDate = DateTime.Now, BucketIds = new List<BucketIds>(), PropertyIds = new List<PropertyIds>() });
            }
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when trip history insert user setting returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_TripHistory_InsertUserSetting_Returns_ValidData()
        {
            //Arrange
            _tripDal.Setup(fake => fake.USP_UC_PL_TripHistory_InsertUserSetting(It.IsAny<string>(), It.IsAny<List<string>>(), It.IsAny<List<string>>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _tripManager.USP_UC_PL_TripHistory_InsertUserSetting(string.Empty, new List<string>(), new List<string>());

            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when trip history insert user setting throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_TripHistory_InsertUserSetting_Throws_SystemException_Error()
        {
            //Arrange 
            _tripDal.Setup(fake => fake.USP_UC_PL_TripHistory_InsertUserSetting(It.IsAny<string>(), It.IsAny<List<string>>(), It.IsAny<List<string>>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _tripManager.USP_UC_PL_TripHistory_InsertUserSetting(string.Empty, new List<string>(), new List<string>());
            }
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when trip history get user setting returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_TripHistory_GetUserSetting_Returns_ValidData()
        {
            //Arrange
            _tripDal.Setup(fake => fake.USP_UC_PL_TripHistory_GetUserSetting(It.IsAny<string>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _tripManager.USP_UC_PL_TripHistory_GetUserSetting(string.Empty);

            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when trip history get user settingy throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_TripHistory_GetUserSettingy_Throws_SystemException_Error()
        {
            //Arrange 
            _tripDal.Setup(fake => fake.USP_UC_PL_TripHistory_GetUserSetting(It.IsAny<string>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _tripManager.USP_UC_PL_TripHistory_GetUserSetting(string.Empty);
            }
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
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
            _tripDal = null;
            _tripManager = null;
        }
        #endregion
    }
}

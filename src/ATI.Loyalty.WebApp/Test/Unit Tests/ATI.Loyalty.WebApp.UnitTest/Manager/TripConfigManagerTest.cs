using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class TripConfigManagerTest
    {
        #region Private Variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<ITripConfigDal> _tripDal = null;
        /// <summary>
        /// The configuration ad group manager
        /// </summary>
        private TripConfigManager _tripManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _tripDal = new Mock<ITripConfigDal>();
            _tripManager = new TripConfigManager(_tripDal.Object);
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

        #region Test Methods
        /// <summary>
        /// Executes the get trip details by identifier when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetTripDetailsById_When_Valid_Data()
        {
            //Arrange
            _tripDal.Setup(temp => temp.GetTripDetailsById(It.IsAny<long>())).Returns(new TripConfiguration
            {
                Active = true,
                BucketsBalances = new List<AdjustBalanceBuckets>
                {
                    new AdjustBalanceBuckets()
                    {
                        BucketViewID = 1,
                        Name = "Point"
                    },
                    new AdjustBalanceBuckets()
                    {
                        BucketViewID = 2,
                        Name = "Comp"
                    }
                },
                Description = "Test",
                Name = "Test Trip",
                TripID = 101,
                TripTypeID = 1,
                SortOrder = 110
            });


            //Act
            var actual = _tripManager.GetTripDetailsById(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.BucketsBalances.Count);
        }

        /// <summary>
        /// Executes the get trip details by identifier throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetTripDetailsById_Throws_Exception()
        {
            //Arrange
            _tripDal.Setup(temp => temp.GetTripDetailsById(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            TripConfiguration actual = null;
            try
            {

                actual = _tripManager.GetTripDetailsById(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get trips configuration when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetTripsConfiguration_When_Valid_Data()
        {
            //Arrange
            List<TripConfiguration> configs = new List<TripConfiguration>();
            configs.Add(new TripConfiguration
            {
                Active = true,
                BucketsBalances = new List<AdjustBalanceBuckets>
                {
                    new AdjustBalanceBuckets()
                    {
                        BucketViewID = 1,
                        Name = "Point"
                    },
                    new AdjustBalanceBuckets()
                    {
                        BucketViewID = 2,
                        Name = "Comp"
                    }
                },
                Description = "Test",
                Name = "Test Trip",
                TripID = 101,
                TripTypeID = 1,
                SortOrder = 110
            });
           
            _tripDal.Setup(temp => temp.GetTripsConfiguration()).Returns(configs);


            //Act
            var actual = _tripManager.GetTripsConfiguration();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }


        /// <summary>
        /// Executes the get trips configuration throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetTripsConfiguration_Throws_Exception()
        {
            //Arrange
            _tripDal.Setup(temp => temp.GetTripsConfiguration()).Throws(new Exception("SQL Exception"));

            //Act
            List<TripConfiguration> actual = null;
            try
            {

                actual = _tripManager.GetTripsConfiguration();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get events when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetEvents_When_Valid_Data()
        {
            //Arrange
            List<TripEvents> evnt = new List<TripEvents>
            {
                new TripEvents
                {
                    Name = "TE",
                    TripEventID = 1
                }
            };
            _tripDal.Setup(temp => temp.GetEvents()).Returns(evnt);

            //Act
            var actual = _tripManager.GetEvents();
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get events throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetEvents_Throws_Exception()
        {
            //Arrange
            _tripDal.Setup(temp => temp.GetEvents()).Throws(new Exception("SQL Exception"));

            //Act
            List<TripEvents> actual = null;
            try
            {
                actual = _tripManager.GetEvents();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the insert trip when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_InsertTrip_When_Valid_Data()
        {
            //Arrange
            _tripDal.Setup(temp => temp.InsertTrip(It.IsAny<TripConfiguration>())).Returns(101);

            //Act
            var actual = _tripManager.InsertTrip(new TripConfiguration());
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(101, actual);
        }

        /// <summary>
        /// Executes the insert trip throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_InsertTrip_Throws_Exception()
        {
            //Arrange
            _tripDal.Setup(temp => temp.InsertTrip(It.IsAny<TripConfiguration>())).Throws(new Exception("SQL Exception"));

            //Act
            long actual = 0;
            try
            {
                actual = _tripManager.InsertTrip(new TripConfiguration());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0,actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the update trip when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateTrip_When_Valid_Data()
        {
            //Arrange
            _tripDal.Setup(temp => temp.UpdateTrip(It.IsAny<TripConfiguration>())).Returns(101);

            //Act
            var actual = _tripManager.UpdateTrip(new TripConfiguration());
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(101, actual);
        }

        /// <summary>
        /// Executes the update trip throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateTrip_Throws_Exception()
        {
            //Arrange
            _tripDal.Setup(temp => temp.UpdateTrip(It.IsAny<TripConfiguration>())).Throws(new Exception("SQL Exception"));

            //Act
            long actual = 0;
            try
            {
                actual = _tripManager.UpdateTrip(new TripConfiguration());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get trip type list when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetTripTypeList_When_Valid_Data()
        {
            //Arrange
            DataSet ds = new DataSet();
            DataTable dt = new DataTable("Table 1");
            ds.Tables.Add(dt);
            _tripDal.Setup(temp => temp.GetTripTypeList()).Returns(ds);


            //Act
            var actual = _tripManager.GetTripTypeList();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get trip type list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetTripTypeList_Throws_Exception()
        {
            //Arrange
            _tripDal.Setup(temp => temp.GetTripTypeList()).Throws(new Exception("SQL Exception"));

            //Act
            DataSet actual = null;
            try
            {
                actual = _tripManager.GetTripTypeList();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        #endregion
    }
}

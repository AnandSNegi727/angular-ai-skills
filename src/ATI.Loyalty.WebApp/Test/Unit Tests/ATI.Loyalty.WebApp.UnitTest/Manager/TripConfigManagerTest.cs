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
        /// Executes the get trip type by id when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetTripTypeById_When_Valid_Data()
        {
            //Arrange
            var expected = new List<TripType> { new TripType { TripTypeID = 1, TripTypeName = "Test Trip Type" } };
            _tripDal.Setup(temp => temp.GetTripTypeById(It.IsAny<long>())).Returns(expected);

            //Act
            var actual = _tripManager.GetTripTypeById(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get trip property group by id when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetTripPropertyGroupById_When_Valid_Data()
        {
            //Arrange
            var expected = new List<TripPropertyGroup> { new TripPropertyGroup { TripPropertyGroupID = 1 } };
            _tripDal.Setup(temp => temp.GetTripPropertyGroupById(It.IsAny<long>())).Returns(expected);

            //Act
            var actual = _tripManager.GetTripPropertyGroupById(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the insert trip type when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_InsertTripType_When_Valid_Data()
        {
            //Arrange
            _tripDal.Setup(temp => temp.InsertTripType(It.IsAny<TripType>())).Returns(1);

            //Act
            var actual = _tripManager.InsertTripType(new TripType());

            //Assert
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the insert trip property group when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_InsertTripPropertyGroup_When_Valid_Data()
        {
            //Arrange
            _tripDal.Setup(temp => temp.InsertTripPropertyGroup(It.IsAny<TripPropertyGroup>())).Returns(1);

            //Act
            var actual = _tripManager.InsertTripPropertyGroup(new TripPropertyGroup());

            //Assert
            Assert.AreEqual(1, actual);
        }

        #endregion
    }
}

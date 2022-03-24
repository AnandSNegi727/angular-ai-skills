using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Interfaces;
using Moq;
using BUSINESS.Manager;
using Entity;
using System.Collections.Generic;
using HA.Flex.DAL;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class VoidPlayerRatingManagerTest
    {
        #region Variable Declaration
        private Mock<IVoidPlayerRatingDal> _voidRatingDal;
        private VoidPlayerRatingManager _manager;
        #endregion

        #region Test Initialize
        [TestInitialize]
        public void Initialize()
        {
            _voidRatingDal = new Mock<IVoidPlayerRatingDal>();
            _manager = new VoidPlayerRatingManager(_voidRatingDal.Object);
        }
        #endregion

        #region Test CleanUp
        [TestCleanup]
        public void CleanUp()
        {
            _voidRatingDal = null;
            _manager = null;
        }
        #endregion

        #region Constants
        private const long IDENTITY_ONE = 1;
        private const string PROPERTY_NAME = "Scarlet PB";
        private const string EXCEPTION_NAME = "System.Exception";
        private const string SOURCE = "Moq";
        #endregion

        #region Unit Test Case
        /// <summary>
        /// Gets the properties success.
        /// </summary>
        [TestMethod]
        public void GetProperties_Success()
        {
            //Arrange
            _voidRatingDal.Setup(fake => fake.GetAllProperties(It.IsAny<bool?>())).Returns(new List<Property>() { new Property() { PropertyId = IDENTITY_ONE, IsSelected = true, PropertyName = PROPERTY_NAME } });

            //Act
            List<Property> properties = _manager.GetAllProperties(true);

            //Assert
            Assert.AreNotEqual(null, properties);
            Assert.AreEqual(IDENTITY_ONE, properties.Count);
            Assert.AreEqual(PROPERTY_NAME, properties[0].PropertyName);
        }

        /// <summary>
        /// Gets the properties throws system exception.
        /// </summary>
        [TestMethod]
        public void GetProperties_Throws_SystemException()
        {
            //Arrange
            _voidRatingDal.Setup(fake => fake.GetAllProperties(It.IsAny<bool?>())).Throws(new Exception { });

            List<Property> properties = null;
            try
            {
                //Act
                properties = _manager.GetAllProperties();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, properties);
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the rating types success.
        /// </summary>
        [TestMethod]
        public void GetRatingTypes_Success()
        {
            //Arrange
            _voidRatingDal.Setup(fake => fake.GetRatingTypeList()).Returns(new List<LookupInfo>() { new LookupInfo() { ID = IDENTITY_ONE, DisplayName = string.Empty, Active = true } });

            //Act
            List<LookupInfo> lookUpInfo = _manager.GetRatingTypeList();

            //Assert
            Assert.IsNotNull(lookUpInfo);
            Assert.AreEqual(IDENTITY_ONE, lookUpInfo.Count);
            Assert.AreEqual(IDENTITY_ONE, lookUpInfo[0].ID);
        }


        /// <summary>
        /// Gets the rating types throws system exception.
        /// </summary>
        [TestMethod]
        public void GetRatingTypes_Throws_SystemException()
        {
            //Arrange
            _voidRatingDal.Setup(fake => fake.GetRatingTypeList()).Throws(new Exception { });

            List<LookupInfo> lookUpInfo = null;
            try
            {
                //Act
                lookUpInfo = _manager.GetRatingTypeList();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.IsNull(lookUpInfo);
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the void player rating success.
        /// </summary>
        [TestMethod]
        public void GetVoidPlayerRating_Success()
        {
            //Arrange
            _voidRatingDal.Setup(fake => fake.GetVoidPlayerRating(It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>())).Returns(new List<VoidPlayerRating>() { new VoidPlayerRating() { RatingId = IDENTITY_ONE } });

            //Act
            List<VoidPlayerRating> voidPlayerRating = _manager.GetVoidPlayerRating(string.Empty, default(long), default(long), string.Empty, string.Empty);

            //Assert
            Assert.IsNotNull(voidPlayerRating);
            Assert.AreEqual(IDENTITY_ONE, voidPlayerRating.Count);
            Assert.AreEqual(IDENTITY_ONE, voidPlayerRating[0].RatingId);
        }


        /// <summary>
        /// Gets the void player rating throws system exception.
        /// </summary>
        [TestMethod]
        public void GetVoidPlayerRating_Throws_SystemException()
        {
            //Arrange
            _voidRatingDal.Setup(fake => fake.GetVoidPlayerRating(It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception { });

            List<VoidPlayerRating> voidRatings = null;
            try
            {
                //Act
                voidRatings = _manager.GetVoidPlayerRating(string.Empty, default(long), default(long), string.Empty, string.Empty);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.IsNull(voidRatings);
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Binds the rating details by rating identifier success.
        /// </summary>
        [TestMethod]
        public void BindRatingDetailsByRatingId_Success()
        {
            //Arrange
            _voidRatingDal.Setup(fake => fake.BindRatingDetailsByRatingId(It.IsAny<long>())).Returns(new DataSet());

            //Act
            DataSet ratingDetails = _manager.BindRatingDetailsByRatingId(default(long));

            //Assert
            Assert.IsNotNull(ratingDetails);
        }

        /// <summary>
        /// Binds the rating details by rating identifier throws system exception.
        /// </summary>
        [TestMethod]
        public void BindRatingDetailsByRatingId_Throws_SystemException()
        {
            //Arrange
            _voidRatingDal.Setup(fake => fake.BindRatingDetailsByRatingId(It.IsAny<long>())).Throws(new Exception { });
            DataSet ratingDetails = null;
            try
            {
                //Act
                ratingDetails = _manager.BindRatingDetailsByRatingId(default(long));
            }
            catch (Exception ex)
            {
                //Assert
                Assert.IsNull(ratingDetails);
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Voids the rating success.
        /// </summary>
        [TestMethod]
        public void VoidRating_Success()
        {
            //Arrange
            _voidRatingDal.Setup(fake => fake.VoidRating(It.IsAny<long>(), It.IsAny<string>())).Returns(IDENTITY_ONE);

            //Act
            long ratingId = _manager.VoidRating(default(long), string.Empty);

            //Assert
            Assert.IsNotNull(ratingId);
            Assert.AreEqual(IDENTITY_ONE, ratingId);
        }

        /// <summary>
        /// Voids the rating throws system exception.
        /// </summary>
        [TestMethod]
        public void VoidRating_Throws_SystemException()
        {
            //Arrange
            _voidRatingDal.Setup(fake => fake.VoidRating(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception { });
            long ratingId = 0;
            try
            {
                //Act
                ratingId = _manager.VoidRating(default(long), string.Empty);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, ratingId);
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }
        #endregion
    }
}

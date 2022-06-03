using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using System.Data;
using ATI.Loyalty.WebApp.Entity;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class PropertyManagerTest
    {
        #region Private Variables

        /// <summary>
        /// The dal
        /// </summary>
        private Mock<IPropertyDAL> _dal = null;

        /// <summary>
        /// The property manager
        /// </summary>
        private PropertyManager _propManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dal = new Mock<IPropertyDAL>();
            _propManager = new PropertyManager(_dal.Object);
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dal = null;
            _propManager = null;
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get all property when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllProperty_When_Valid_Data()
        {
            //Arrange
            DataSet ds = new DataSet();
            DataTable dt = new DataTable("Table 1");
            ds.Tables.Add(dt);
            _dal.Setup(temp => temp.GetAllProperty(It.IsAny<int>())).Returns(ds);

            //Act
            var actual = _propManager.GetAllProperty(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get all property throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllProperty_Throws_Exception()
        {
            //Arrange
            _dal.Setup(temp => temp.GetAllProperty(It.IsAny<int>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet actual = null;
            try
            {
                actual = _propManager.GetAllProperty(1);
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
        /// Executes the get non property play property when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetNonPropPlayProperty_When_Valid_Data()
        {
            //Arrange
            DataSet ds = new DataSet();
            DataTable dt = new DataTable("Table 1");
            ds.Tables.Add(dt);
            _dal.Setup(temp => temp.GetNonPropPlayProperty(It.IsAny<long>(),It.IsAny<string>(),It.IsAny<bool>())).Returns(ds);

            //Act
            var actual = _propManager.GetNonPropPlayProperty(1,"P1,P2,",true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get non property play property throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetNonPropPlayProperty_Throws_Exception()
        {
            //Arrange
            _dal.Setup(temp => temp.GetNonPropPlayProperty(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet actual = null;
            try
            {
                actual = _propManager.GetNonPropPlayProperty(1, "P1,P2,", true);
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
        /// Executes the get all list property when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllListProperty_When_Valid_Data()
        {
            //Arrange
            DataSet ds = new DataSet();
            DataTable dt = new DataTable("Table 1");
            ds.Tables.Add(dt);
            _dal.Setup(temp => temp.GetAllListProperty()).Returns(ds);

            //Act
            var actual = _propManager.GetAllListProperty();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get all list property throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllListProperty_Throws_Exception()
        {
            //Arrange
            _dal.Setup(temp => temp.GetAllListProperty()).Throws(new Exception("SQL Exception"));

            //Act
            DataSet actual = null;
            try
            {
                actual = _propManager.GetAllProperty(1);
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
        /// Executes the get property image by property identifier when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetPropertyImageByPropertyID_When_Valid_Data()
        {
            //Arrange
            _dal.Setup(temp => temp.GetPropertyImageByPropertyID(It.IsAny<long>())).Returns(new PropertyImage {
                Active=true,
                PropertyImageId=1,
                PropertyId=1       
            });

            //Act
            var actual = _propManager.GetPropertyImageByPropertyID(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.PropertyImageId);
        }

        /// <summary>
        /// Executes the get property image by property identifier throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetPropertyImageByPropertyID_Throws_Exception()
        {
            //Arrange
            _dal.Setup(temp => temp.GetPropertyImageByPropertyID(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            PropertyImage actual = null;
            try
            {
                actual = _propManager.GetPropertyImageByPropertyID(1);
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
        /// Executes the insert property image when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_InsertPropertyImage_When_Valid_Data()
        {
            //Arrange
            _dal.Setup(temp => temp.InsertPropertyImage(It.IsAny<PropertyImage>())).Returns(1);

            //Act
            var actual = _propManager.InsertPropertyImage(new PropertyImage());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the insert property image throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_InsertPropertyImage_Throws_Exception()
        {
            //Arrange
            _dal.Setup(temp => temp.InsertPropertyImage(It.IsAny<PropertyImage>())).Throws(new Exception("SQL Exception"));

            //Act
            long actual = -1;
            try
            {
                actual = _propManager.InsertPropertyImage(new PropertyImage());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        #endregion
    }
}

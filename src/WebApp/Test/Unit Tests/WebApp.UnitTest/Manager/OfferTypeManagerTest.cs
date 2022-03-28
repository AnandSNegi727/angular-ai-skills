using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Manager;
using BUSINESS.Interfaces;
using Moq;
using System.Data;
using System.Collections.Generic;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class OfferTypeManagerTest
    {
        #region Private Variables

        private Mock<IOfferTypeDAL> _offerTypeManagerDAL = null;
        private OfferTypeManager _offerTypeManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _offerTypeManagerDAL = new Mock<IOfferTypeDAL>();
            _offerTypeManager = new OfferTypeManager(_offerTypeManagerDAL.Object);
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _offerTypeManagerDAL = null;
            _offerTypeManager = null;
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get offer type list data when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferTypeListData_When_Valid_Data()
        {
            //Arrange
            DataSet ds = new DataSet();
            DataTable dt = new DataTable("Table 1");
            ds.Tables.Add(dt);
            _offerTypeManagerDAL.Setup(temp => temp.GetOfferTypeListData(It.IsAny<string>(), It.IsAny<bool?>())).Returns(ds);


            //Act
            var actual = _offerTypeManager.GetOfferTypeListData("Promo", true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get offer type list data throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferTypeListData_Throws_Exception()
        {
            //Arrange
            _offerTypeManagerDAL.Setup(temp => temp.GetOfferTypeListData(It.IsAny<string>(), It.IsAny<bool?>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet actual = null;
            try
            {

                actual = _offerTypeManager.GetOfferTypeListData("Promo", true);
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
        /// Executes the insert offer type when no error.
        /// </summary>
        [TestMethod]
        public void Execute_InsertOfferType_When_No_Error()
        {
            //Arrange
            Entity.OfferType ot = new Entity.OfferType
            {
                OfferTypeId = 23,
                OfferTypeName = "Promo",
                WebAppRedeemable = true
            };
            _offerTypeManagerDAL.Setup(temp => temp.InsertOfferType(It.IsAny<Entity.OfferType>())).Returns(1);

            //Act
            var actual = _offerTypeManager.InsertOfferType(ot);

            //Assert
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the insert offer type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_InsertOfferType_Throws_Exception()
        {

            //Arrange
            Entity.OfferType ot = new Entity.OfferType
            {
                OfferTypeId = 23,
                OfferTypeName = "Promo",
                WebAppRedeemable = true
            };
            _offerTypeManagerDAL.Setup(temp => temp.InsertOfferType(It.IsAny<Entity.OfferType>())).Throws(new Exception("SQL Exception"));

            //Act
            long actual = 0;
            try
            {

                actual = _offerTypeManager.InsertOfferType(ot);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the update offer type when no error.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateOfferType_When_No_Error()
        {
            //Arrange
            Entity.OfferType ot = new Entity.OfferType
            {
                OfferTypeId = 23,
                OfferTypeName = "Promo",
                WebAppRedeemable = true
            };
            _offerTypeManagerDAL.Setup(temp => temp.UpdateOfferType(It.IsAny<Entity.OfferType>())).Returns(1);

            //Act
            var actual = _offerTypeManager.UpdateOfferType(ot);

            //Assert
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the update offer type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateOfferType_Throws_Exception()
        {

            //Arrange
            Entity.OfferType ot = new Entity.OfferType
            {
                OfferTypeId = 23,
                OfferTypeName = "Promo",
                WebAppRedeemable = true
            };
            _offerTypeManagerDAL.Setup(temp => temp.UpdateOfferType(It.IsAny<Entity.OfferType>())).Throws(new Exception("SQL Exception"));

            //Act
            long actual = 0;
            try
            {

                actual = _offerTypeManager.UpdateOfferType(ot);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get offer type when no error.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferType_When_No_Error()
        {
            //Arrange
            List<Entity.OfferType> lstOfferType = new List<Entity.OfferType>();

            Entity.OfferType ot = new Entity.OfferType
            {
                OfferTypeId = 23,
                OfferTypeName = "Promo",
                WebAppRedeemable = true
            };
            lstOfferType.Add(ot);
            _offerTypeManagerDAL.Setup(temp => temp.GetOfferType(It.IsAny<Entity.OfferType>())).Returns(lstOfferType);

            //Act
            List<Entity.OfferType> actual = _offerTypeManager.GetOfferType(ot);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get offer type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferType_Throws_Exception()
        {

            //Arrange
            List<Entity.OfferType> lstOfferType = new List<Entity.OfferType>();

            Entity.OfferType ot = new Entity.OfferType
            {
                OfferTypeId = 23,
                OfferTypeName = "Promo",
                WebAppRedeemable = true
            };
            lstOfferType.Add(ot);

            _offerTypeManagerDAL.Setup(temp => temp.GetOfferType(It.IsAny<Entity.OfferType>())).Throws(new Exception("SQL Exception"));

            //Act
            List<Entity.OfferType> actual = null;
            try
            {

                actual = _offerTypeManager.GetOfferType(ot);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get offer sub type when no error.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferSubType_When_No_Error()
        {
            //Arrange
            List<Entity.OfferSubType> lstOfferType = new List<Entity.OfferSubType>();

            Entity.OfferSubType ot = new Entity.OfferSubType
            {
                OfferTypeId = 23,
                OfferSubTypeId = 11,
                OfferSubTypeName = "Test"
            };
            lstOfferType.Add(ot);
            _offerTypeManagerDAL.Setup(temp => temp.GetOfferSubType(It.IsAny<Entity.OfferSubType>())).Returns(lstOfferType);

            //Act
            List<Entity.OfferSubType> actual = _offerTypeManager.GetOfferSubType(ot);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get offer sub type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferSubType_Throws_Exception()
        {

            //Arrange
            List<Entity.OfferSubType> lstOfferType = new List<Entity.OfferSubType>();

            Entity.OfferSubType ot = new Entity.OfferSubType
            {
                OfferTypeId = 23,
                OfferSubTypeId = 11,
                OfferSubTypeName = "Test"
            };
            lstOfferType.Add(ot);

            _offerTypeManagerDAL.Setup(temp => temp.GetOfferSubType(It.IsAny<Entity.OfferSubType>())).Throws(new Exception("SQL Exception"));

            //Act
            List<Entity.OfferSubType> actual = null;
            try
            {

                actual = _offerTypeManager.GetOfferSubType(ot);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the insert offer sub type when no error.
        /// </summary>
        [TestMethod]
        public void Execute_InsertOfferSubType_When_No_Error()
        {
            //Arrange
            Entity.OfferSubType ot = new Entity.OfferSubType
            {
                OfferTypeId = 23,
                OfferSubTypeId = 11,
                OfferSubTypeName = "Test"
            };
            _offerTypeManagerDAL.Setup(temp => temp.InsertOfferSubType(It.IsAny<Entity.OfferSubType>())).Returns(1);

            //Act
            var actual = _offerTypeManager.InsertOfferSubType(ot);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the insert offer sub type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_InsertOfferSubType_Throws_Exception()
        {

            //Arrange
            Entity.OfferSubType ot = new Entity.OfferSubType
            {
                OfferTypeId = 23,
                OfferSubTypeId = 11,
                OfferSubTypeName = "Test"
            };
            _offerTypeManagerDAL.Setup(temp => temp.InsertOfferSubType(It.IsAny<Entity.OfferSubType>())).Throws(new Exception("SQL Exception"));

            //Act
            long actual = 0;
            try
            {

                actual = _offerTypeManager.InsertOfferSubType(ot);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the update offer sub type when no error.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateOfferSubType_When_No_Error()
        {
            //Arrange
            Entity.OfferSubType ot = new Entity.OfferSubType
            {
                OfferTypeId = 23,
                OfferSubTypeId = 11,
                OfferSubTypeName = "Test"
            };
            _offerTypeManagerDAL.Setup(temp => temp.UpdateOfferSubType(It.IsAny<Entity.OfferSubType>())).Returns(1);

            //Act
            var actual = _offerTypeManager.UpdateOfferSubType(ot);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the update offer sub type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateOfferSubType_Throws_Exception()
        {

            //Arrange
            Entity.OfferSubType ot = new Entity.OfferSubType
            {
                OfferTypeId = 23,
                OfferSubTypeId = 11,
                OfferSubTypeName = "Test"
            };
            _offerTypeManagerDAL.Setup(temp => temp.UpdateOfferSubType(It.IsAny<Entity.OfferSubType>())).Throws(new Exception("SQL Exception"));

            //Act
            long actual = 0;
            try
            {

                actual = _offerTypeManager.UpdateOfferSubType(ot);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, actual);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        #endregion      
    }
}

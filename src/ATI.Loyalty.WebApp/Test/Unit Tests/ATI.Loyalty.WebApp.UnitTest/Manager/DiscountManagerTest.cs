using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Manager;
using BUSINESS.Interfaces;
using System.Collections.Generic;
using Entity;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class DiscountManagerTest
    {

        #region Private Variables

        private Mock<IDiscountPromotionDAL> _discountManagerDAL = null;
        private DiscountManager _discountManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _discountManagerDAL = new Mock<IDiscountPromotionDAL>();
            _discountManager = new DiscountManager(_discountManagerDAL.Object);
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get discount history when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetDiscountHistory_When_Valid_Data()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetDiscountHistory(It.IsAny<string>(), It.IsAny<long>())).Returns(new List<DiscountDetail> {
                new DiscountDetail
                {
                    DiscountAmount=20,
                    DiscountHistoryID =10001,
                    DiscountID =2567,
                    DiscountName="Promotional Discount",
                    FlatAmount=20,
                    OutletID= "1",
                    Percentage=20,
                    Property="MC",
                    TotalAmount=20,
                    UserID="1000021"
                }
            });

            //Act
            var actual = _discountManager.GetDiscountHistory("MC00001024", 10001);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get discount history throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetDiscountHistory_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetDiscountHistory(It.IsAny<string>(), It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            List<DiscountDetail> actual = null;
            try
            {

                actual = _discountManager.GetDiscountHistory("MC00001024", 10001);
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
        /// Executes the get all discount locations when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllDiscountLocations_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetAllDiscountLocations(It.IsAny<long?>())).Returns(new List<Property> {
                new Property
                {
                    IsPropertyGroup=true,
                    IsSelected=true,
                    PropertyId=01,
                    PropertyName="MC"
                }
            });

            //Act
            var actual = _discountManager.GetAllDiscountLocations(2567);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get all discount locations throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllDiscountLocations_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetAllDiscountLocations(It.IsAny<long?>())).Throws(new Exception("SQL Exception"));

            //Act
            List<Property> actual = null;
            try
            {

                actual = _discountManager.GetAllDiscountLocations(2567);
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
        /// Executes the get discount property mapping when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetDiscountPropertyMapping_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetDiscountPropertyMapping(It.IsAny<long>())).Returns(new List<Property> {
                new Property
                {
                    IsPropertyGroup=true,
                    IsSelected=true,
                    PropertyId=01,
                    PropertyName="MC"
                }
            });

            //Act
            var actual = _discountManager.GetDiscountPropertyMapping(2567);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get discount property mapping throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetDiscountPropertyMapping_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetDiscountPropertyMapping(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            List<Property> actual = null;
            try
            {

                actual = _discountManager.GetDiscountPropertyMapping(2567);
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
        /// Executes the get list query when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetListQuery_When_ValidData()
        {
            //Arrange
            Dictionary<int, string> listQuery = new Dictionary<int, string>();
            listQuery.Add(1, "Test Query");
            _discountManagerDAL.Setup(x => x.GetListQuery(It.IsAny<long>(), It.IsAny<string>())).Returns(listQuery);

            //Act
            var actual = _discountManager.GetListQuery(2567, "Test");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get list query throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetListQuery_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetListQuery(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            Dictionary<int, string> actual = null;
            try
            {

                actual = _discountManager.GetListQuery(2567, "Test");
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
        /// Executes the delete criteria value when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_DeleteCriteriaValue_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.DeleteCriteriaValue(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>()));

            //Act
            _discountManager.DeleteCriteriaValue(257, 2567, "Test");

            //Assert
            _discountManagerDAL.Verify(x => x.DeleteCriteriaValue(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Executes the delete criteria value throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_DeleteCriteriaValue_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.DeleteCriteriaValue(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act          
            try
            {
                _discountManager.DeleteCriteriaValue(257, 2567, "Test");

            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Executes the get alldiscount group when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetAlldiscountGroup_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetAlldiscountGroup(It.IsAny<long?>())).Returns(new List<TerminalGroup> {
                new TerminalGroup
                {
                    Active=true,
                    CreatedBy="TestUser",
                    GroupName="TestGroup",
                    OfferID=1234,
                    PropertyID=1,
                    TerminalGroupID=23,
                    UpdatedBy="TestGroup"
                }
            });

            //Act
            var actual = _discountManager.GetAlldiscountGroup(2567);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get alldiscount group throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetAlldiscountGroup_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetAlldiscountGroup(It.IsAny<long?>())).Throws(new Exception("SQL Exception"));

            //Act
            List<TerminalGroup> actual = null;
            try
            {

                actual = _discountManager.GetAlldiscountGroup(2567);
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
        /// Executes the insert group discount mapping when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_InsertGroupDiscountMapping_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.InsertGroupDiscountMapping(It.IsAny<long>(), It.IsAny<string>()));

            //Act
            _discountManager.InsertGroupDiscountMapping(2567, "1,2");

            //Assert
            _discountManagerDAL.Verify(x => x.InsertGroupDiscountMapping(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Executes the insert group discount mapping throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_InsertGroupDiscountMapping_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.InsertGroupDiscountMapping(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            try
            {

                _discountManager.InsertGroupDiscountMapping(2567, "1,2");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Executes the get group discount mapping when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetGroupDiscountMapping_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetGroupDiscountMapping(It.IsAny<long>())).Returns(new DataTable());

            //Act
            var actual = _discountManager.GetGroupDiscountMapping(2567);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Rows.Count);
        }

        /// <summary>
        /// Executes the get group discount mapping throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetGroupDiscountMapping_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetGroupDiscountMapping(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            try
            {
                _discountManager.GetGroupDiscountMapping(2567);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the create discount promotion when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_CreateDiscountPromotion_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.CreateDiscountPromotion(It.IsAny<DiscountPromotion>()));

            //Act
            _discountManager.CreateDiscountPromotion(new DiscountPromotion());

            //Assert
            _discountManagerDAL.Verify(x => x.CreateDiscountPromotion(It.IsAny<DiscountPromotion>()), Times.Once);
        }

        /// <summary>
        /// Executes the create discount promotion throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_CreateDiscountPromotion_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.CreateDiscountPromotion(It.IsAny<DiscountPromotion>())).Throws(new Exception("SQL Exception"));

            //Act
            try
            {

                _discountManager.CreateDiscountPromotion(new DiscountPromotion());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the update discount promotion when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateDiscountPromotion_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.UpdateDiscountPromotion(It.IsAny<DiscountPromotion>()));

            //Act
            _discountManager.UpdateDiscountPromotion(new DiscountPromotion());

            //Assert
            _discountManagerDAL.Verify(x => x.UpdateDiscountPromotion(It.IsAny<DiscountPromotion>()), Times.Once);
        }

        /// <summary>
        /// Executes the update discount promotion throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateDiscountPromotion_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.UpdateDiscountPromotion(It.IsAny<DiscountPromotion>())).Throws(new Exception("SQL Exception"));

            //Act
            try
            {

                _discountManager.UpdateDiscountPromotion(new DiscountPromotion());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get discount promotion detail when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetDiscountPromotionDetail_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetDiscountPromotionDetail(It.IsAny<long>())).Returns(new DiscountPromotion
            {
                Amount = 20,
                CreatedBy = "Test User",
                DailyMaximum = 200,
                DailyUsage = 2000,
                DiscountID = 1234,
                DiscountTypeID = 2,
                IsActive = true,
                Name = "DD"
            });

            //Act
            var actual = _discountManager.GetDiscountPromotionDetail(2567);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2000, actual.DailyUsage);
        }

        /// <summary>
        /// Executes the get discount promotion detail throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetDiscountPromotionDetail_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetDiscountPromotionDetail(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            try
            {

                _discountManager.GetDiscountPromotionDetail(2567);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get available discount when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetAvailableDiscount_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetAvailableDiscounts(It.IsAny<string>())).Returns(new List<DiscountDetail>{
                new DiscountDetail
                {
                    DiscountAmount=20,
                    DiscountHistoryID =10001,
                    DiscountID =2567,
                    DiscountName="Promotional Discount",
                    FlatAmount=20,
                    OutletID= "1",
                    Percentage=20,
                    Property="MC",
                    TotalAmount=20,
                    UserID="1000021"
                }
            });

            //Act
            var actual = _discountManager.GetAvailableDiscount("MC00001036");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Executes the get available discount throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetAvailableDiscount_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetAvailableDiscounts(It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act

            try
            {
                _discountManager.GetAvailableDiscount("MC00001036");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get discount criteria list when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetDiscountCriteriaList_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetDiscountCriteriaList()).Returns(new DataTable());

            //Act
            var actual = _discountManager.GetDiscountCriteriaList();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Rows.Count);
        }

        /// <summary>
        /// Executes the get discount criteria list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetDiscountCriteriaList_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetDiscountCriteriaList()).Throws(new Exception("SQL Exception"));

            //Act
            try
            {
                _discountManager.GetDiscountCriteriaList();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("SQL Exception", ex.Message);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get discount criteria by discount identifier when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetDiscountCriteriaByDiscountID_When_ValidData()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetDiscountCriteriByDiscountID(It.IsAny<long>())).Returns(new DataTable());

            //Act
            var actual = _discountManager.GetDiscountCriteriaByDiscountID(1234);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Rows.Count);
        }

        /// <summary>
        /// Executes the get discount criteria by discount identifier throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetDiscountCriteriaByDiscountID_Throws_Exception()
        {
            //Arrange
            _discountManagerDAL.Setup(x => x.GetDiscountCriteriByDiscountID(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            try
            {
                _discountManager.GetDiscountCriteriaByDiscountID(1234);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("SQL Exception", ex.Message);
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
            _discountManager = null;
            _discountManagerDAL = null;
        }
        #endregion      
    }
}

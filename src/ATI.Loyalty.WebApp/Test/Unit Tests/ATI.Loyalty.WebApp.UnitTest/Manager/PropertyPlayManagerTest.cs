using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using Moq;
using System.Data;
using System.Collections.Generic;


namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class PropertyPlayManagerTest
    {
        #region Constants
        /// <summary>
        /// The zero
        /// </summary>
        private const long ONE = 1;
        /// <summary>
        /// The moq
        /// </summary>
        private const string MOQ = "Moq";
        #endregion

        #region Private Variables
        /// <summary>
        /// The property play dal
        /// </summary>
        private Mock<IPropertyPlayDAL> _propPlayDal = null;
        /// <summary>
        /// The propPlay manager
        /// </summary>
        private PropertyPlayManager _propPlayManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _propPlayDal = new Mock<IPropertyPlayDAL>();
            _propPlayManager = new PropertyPlayManager(_propPlayDal.Object);

        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _propPlayDal = null;
            _propPlayManager = null;
        }
        #endregion

        #region Test Methods

        [TestMethod]
        /// <summary>
        /// Executes the get property play when method returns valid data.
        /// </summary>
        public void Execute_When_GetPropertyPlay_Returns_ValidData()
        {
            //Arrange
            _propPlayDal.Setup(fake => fake.GetPropertyPlay(It.IsAny<long>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _propPlayManager.GetPropertyPlay(ONE);
            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        /// <summary>
        /// Executes the get property play when method returns error.
        /// </summary>
        public void Execute_When_GetPropertyPlay_Throws_SystemException_Error()
        {
            //Arrange 
            _propPlayDal.Setup(fake => fake.GetPropertyPlay(It.IsAny<long>())).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _propPlayManager.GetPropertyPlay(ONE);
            }

            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        [TestMethod]
        /// <summary>
        /// Executes the validate property config when method returns valid data.
        /// </summary>
        public void Execute_When_ValidatePropertyConfig_Returns_ValidData()
        {
            //Arrange
            _propPlayDal.Setup(fake => fake.ValidatePropertyConfig(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Returns(true);

            //Act
            bool ds = _propPlayManager.ValidatePropertyConfig(MOQ, ONE, MOQ);
            //Assert
            Assert.AreEqual(true, ds);
        }

        [TestMethod]
        /// <summary>
        /// Executes the validate property config when method returns error.
        /// </summary>
        public void Execute_When_ValidatePropertyConfig_Throws_SystemException_Error()
        {
            //Arrange
            bool ds = false;
            _propPlayDal.Setup(fake => fake.ValidatePropertyConfig(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception { });

            //Act
            try
            {
                ds = _propPlayManager.ValidatePropertyConfig(MOQ, ONE, MOQ);
            }

            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        #endregion
    }
}

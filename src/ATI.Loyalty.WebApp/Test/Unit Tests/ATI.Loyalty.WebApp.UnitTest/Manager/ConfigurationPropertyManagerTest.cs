using System;
using System.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.BUSINESS;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class ConfigurationPropertyManagerTest
    {
        #region Private Variables
        /// <summary>
        /// The configuration property dal
        /// </summary>
        private Mock<IConfigurationPropertyDAL> _configurationPropertyDAL = null;
        /// <summary>
        /// The configuration property manager
        /// </summary>
        private ConfigurationPropertyManager _configurationPropertyManager = null;
        #endregion

        #region Private Constants
        /// <summary>
        /// The moq
        /// </summary>
        private const string MOQ = "Moq";
        /// <summary>
        /// The system exception
        /// </summary>
        private const string SYSTEM_EXCEPTION = "System.Exception";
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _configurationPropertyDAL = new Mock<IConfigurationPropertyDAL>();
            _configurationPropertyManager = new ConfigurationPropertyManager(_configurationPropertyDAL.Object);
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the when get configuration property details returns empty data.
        /// </summary>
        [TestMethod]
        public void Execute_When_getConfigurationPropertyDetails_Returns_EmptyData()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getConfigurationPropertyDetails(It.IsAny<long>())).Returns(new DataSet { });
            //Act
            DataSet ds = null;
            ds = _configurationPropertyManager.getConfigurationPropertyDetails(0);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get configuration property returns valid dataset.
        /// </summary>
        [TestMethod]
        public void Execute_When_getConfigurationProperty_Returns_Valid_Dataset()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getConfigurationProperty(It.IsAny<string>(), It.IsAny<bool>())).Returns(new DataSet { });
            //Act
            DataSet ds = null;
            ds = _configurationPropertyManager.getConfigurationProperty(string.Empty, true);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get configuration property throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_getConfigurationProperty_Throws_Exception()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getConfigurationProperty(It.IsAny<string>(), It.IsAny<bool>())).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _configurationPropertyManager.getConfigurationProperty(string.Empty, true);
            }
            //Assert
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when get configuration property details returns valid dataset.
        /// </summary>
        [TestMethod]
        public void Execute_When_getConfigurationPropertyDetails_Returns_Valid_Dataset()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getConfigurationPropertyDetails(It.IsAny<string>())).Returns(new DataSet { });
            //Act
            DataSet ds = null;
            ds = _configurationPropertyManager.getConfigurationPropertyDetails(string.Empty);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get all printers in property returns valid dataset.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetAllPrintersInProperty_Returns_valid_Dataset()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.GetAllPrintersInProperty(It.IsAny<long>())).Returns(new DataSet { });
            //Act
            DataSet ds = null;
            ds = _configurationPropertyManager.GetAllPrintersInProperty(0);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get configuration host property details returns valid dataset.
        /// </summary>
        [TestMethod]
        public void Execute_When_getConfigurationHostPropertyDetails_Returns_Valid_Dataset()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getConfigurationHostPropertyDetails()).Returns(new DataSet { });
            //Act
            DataSet ds = null;
            ds = _configurationPropertyManager.getConfigurationHostPropertyDetails();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when update configuration property returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_updateConfigurationProperty_Returns_True()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.updateConfigurationProperty(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool?>())).Returns(true);
            //Act
            bool result = false;
            result = _configurationPropertyManager.updateConfigurationProperty(0, string.Empty, string.Empty, string.Empty, false, false, false, false, string.Empty, string.Empty, string.Empty, string.Empty, DateTime.Now, string.Empty, null, null, null, string.Empty, null, string.Empty, string.Empty, null, string.Empty, string.Empty, string.Empty, null, false, 0, string.Empty, string.Empty, false, false);
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when update configuration property throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_updateConfigurationProperty_Throws_Exception()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.updateConfigurationProperty(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool?>())).Throws(new Exception { });
            //Arrange
            bool result = false;
            //Act
            try
            {
                result = _configurationPropertyManager.updateConfigurationProperty(0, string.Empty, string.Empty, string.Empty, false, false, false, false, string.Empty, string.Empty, string.Empty, string.Empty, DateTime.Now, string.Empty, null, null, null, string.Empty, null, string.Empty, string.Empty, null, string.Empty, string.Empty, string.Empty, null, false, 0, string.Empty, string.Empty, false, false);
            }
            //Assert
            catch (Exception ex)
            {
                Assert.AreEqual(false, result);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when add configuration property returns zero.
        /// </summary>
        [TestMethod]
        public void Execute_When_AddConfigurationProperty_Returns_Zero()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.AddConfigurationProperty(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool?>())).Returns(0);
            //Act
            int result = -1;
            result = _configurationPropertyManager.AddConfigurationProperty(0, string.Empty, string.Empty, string.Empty, false, false, false, false, string.Empty, string.Empty, string.Empty, string.Empty, DateTime.Now, string.Empty, null, null, null, string.Empty, null, string.Empty, string.Empty, null, string.Empty, string.Empty, string.Empty, null, false, 0, string.Empty, string.Empty, false, false);
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);

        }

        [TestMethod]
        public void Execute_When_AddConfigurationProperty_Throws_Execption()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.AddConfigurationProperty(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<bool>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool?>())).Throws(new Exception { });
            //Act
            int result = -1;
            try
            {
                result = _configurationPropertyManager.AddConfigurationProperty(0, string.Empty, string.Empty, string.Empty, false, false, false, false, string.Empty, string.Empty, string.Empty, string.Empty, DateTime.Now, string.Empty, null, null, null, string.Empty, null, string.Empty, string.Empty, null, string.Empty, string.Empty, string.Empty, null, false, 0, string.Empty,string.Empty, false, false);
            }
            //Assert
            catch (Exception ex)
            {
                Assert.AreEqual(-1, result);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());

            }
        }

        [TestMethod]
        public void Execute_When_UpdateConfigurationPropertyDetail_Returns_True()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.updateConfigurationPropertyDetail(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(true);
            //Act
            bool result = false;
            result = _configurationPropertyManager.UpdateConfigurationPropertyDetail(0, 0, 0, string.Empty, string.Empty, string.Empty, false, string.Empty);
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void Execute_When_AddConfigurationPropertyDetail_Returns_Zero()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.AddConfigurationPropertyDetail(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(0);
            //Act
            int result = -1;
            result = _configurationPropertyManager.AddConfigurationPropertyDetail(0, 0, string.Empty, string.Empty, string.Empty, false, string.Empty);
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Execute_When_GetRegions_Returns_Valid_Dataset()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getRegions()).Returns(new DataSet { });
            //Act
            DataSet ds = null;
            ds = _configurationPropertyManager.getRegions();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_When_GetRegions_Throws_Exception()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getRegions()).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _configurationPropertyManager.getRegions();
            }
            //Assert
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_When_GetHost_Returns_valid_Dataset()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getHost()).Returns(new DataSet { });
            //Act
            DataSet ds = null;
            ds = _configurationPropertyManager.getHost();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_When_GetHost_Throws_Error()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getHost()).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _configurationPropertyManager.getHost();
            }
            //Assert
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_When_GetUniverseHost_Returns_Valid_Dataset()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getUniverseHost()).Returns(new DataSet { });
            //Act
            DataSet ds = null;
            ds = _configurationPropertyManager.getUniverseHost();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_When_GetUniverseHost_Throws_Exception()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.getUniverseHost()).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _configurationPropertyManager.getUniverseHost();
            }
            //Assert
            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_When_DeleteProperty_Returns_True()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.deleteProperty(It.IsAny<long>())).Returns(true);
            //Act
            bool result = false;
            result = _configurationPropertyManager.deleteProperty(0);
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void Execute_When_DeleteProperty_Returns_False()
        {
            //Arrange
            _configurationPropertyDAL.Setup(fake => fake.deleteProperty(It.IsAny<long>())).Returns(false);
            //Act
            bool result = true;
            result = _configurationPropertyManager.deleteProperty(0);
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _configurationPropertyDAL = null;
            _configurationPropertyManager = null;
        }
        #endregion
    }
}

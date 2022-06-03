using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// Test Class for Config Bucket Detail Manager.
    /// </summary>
    [TestClass]
    public class ConfigBucketDetailManagerTest
    {
        #region Private Variables
        private Mock<IConfigBucketDetailDAL> _dal = null;
        private ConfigBucketDetailManager _manager = null; 
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dal = new Mock<IConfigBucketDetailDAL>();
            _manager = new ConfigBucketDetailManager(_dal.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleans up.
        /// </summary>
        [TestCleanup]
        public void CleanUp()
        {
            _manager = null;
            _dal = null;
        }
        #endregion

        #region Test Methods
        /// <summary>
        /// Executes get all property success.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllProperty_Success()
        {
            //Arrange
            _dal.Setup(fake => fake.getAllProperty()).Returns(new DataSet());

            //Act
            DataSet result = _manager.GetAllProperty();

            //Assert
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Executes get all property throws SQL exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllProperty_ThrowsSQLException()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dal.Setup(fake => fake.getAllProperty()).Throws(exception);

            try
            {
                //Act
                DataSet result = _manager.GetAllProperty();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        [TestMethod]
        public void Execute_GetAllBucket()
        {
            //Arrange
            _dal.Setup(fake => fake.getBucket()).Returns(new DataSet());

            //Act
            DataSet result = _manager.GetBucket();

            //Assert
            Assert.IsNotNull(result);
        }
        #endregion
    }
}

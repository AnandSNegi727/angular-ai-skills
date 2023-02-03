using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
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
    [TestClass]
    public class ConfigDetailsManagerTest
    {
        #region Private Variables
        private Mock<IConfigBucketDetailDAL> _dal = null;
        private ConfigDetailsManager _configDetailsManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dal = new Mock<IConfigBucketDetailDAL>();
            _configDetailsManager = new ConfigDetailsManager();
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleans up.
        /// </summary>
        [TestCleanup]
        public void CleanUp()
        {
            _configDetailsManager = null;
            _dal = null;
        }
        #endregion

        [TestMethod]
        public void Execute_getPwdExpNotifyPeriod_Success()
        {
            //Act
            int result = _configDetailsManager.getPwdExpNotifyPeriod();

            //Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Execute_GetConfigDetailsInfo_Success()
        {
            //Arrange
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _dal.Setup(fake => fake.getAllProperty()).Throws(exception);

            //Act
            DataSet result = _configDetailsManager.GetConfigDetailsInfo();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        [Ignore]
        [TestMethod]
        public void Execute_GetPropertyConfig_Success()
        {
            //Act
            List<UC_X_ConfigPropDetail> result = _configDetailsManager.GetPropertyConfig("Test", 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }
    }
}

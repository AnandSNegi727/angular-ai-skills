using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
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
    public class DashboardPlayPlusManagerTest
    {
        #region Private Variables
        private DashboardPlayPlusManager _dashboardPlayPlusManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dashboardPlayPlusManager = new DashboardPlayPlusManager();
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleans up.
        /// </summary>
        [TestCleanup]
        public void CleanUp()
        {
            _dashboardPlayPlusManager = null;
        }
        #endregion

        [TestMethod]
        public void Execute_GetPlayPlusTransaction_Success()
        {
            //Act
            DataSet result = _dashboardPlayPlusManager.GetPlayPlusTransaction(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        [TestMethod]
        public void Execute_GetPlayPlusDetail_Success()
        {
            //Act
            DataSet result = _dashboardPlayPlusManager.GetPlayPlusDetail(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result.Tables.Count >= 0);
        }

        [TestMethod]
        public void Execute_UpdateCustomButtonConfig_Success()
        {
            //Act
            int result = _dashboardPlayPlusManager.CheckPlayPlusFlag(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }
    }
}

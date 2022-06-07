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
    public class CustomButtonConfigurationManagerTest
    {
        #region Private Variables
        private CustomButtonConfigurationManager _customButtonConfigurationManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _customButtonConfigurationManager = new CustomButtonConfigurationManager();
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleans up.
        /// </summary>
        [TestCleanup]
        public void CleanUp()
        {
            _customButtonConfigurationManager = null;
        }
        #endregion

        [TestMethod]
        public void Execute_UpdateCustomButtonConfig_Success()
        {
            //Act
            long result = _customButtonConfigurationManager.UpdateCustomButtonConfig(new Entity.CustomButtonConfigurationEntity() { Active = true, Dashboard = true, ID = 1, MenuOption = true, IsChrome = true, UniversalPlayerID = true, UpdatedDate = DateTime.Today });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Execute_GetCustomButtonDetail_Success()
        {
            //Act
            List<CustomButtonConfigurationEntity> result = _customButtonConfigurationManager.GetCustomButtonDetail(new Entity.CustomButtonConfigurationEntity() { Active = true, Dashboard = true, ID = 1, MenuOption = true, IsChrome = true, UniversalPlayerID = true, UpdatedDate = DateTime.Today });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void Execute_GetCorpProp_Success()
        {
            //Act
            string result = _customButtonConfigurationManager.GetCorpProp("Test");

            //Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void Execute_GetADGroupCorpProp_Success()
        {
            //Act
            string result = _customButtonConfigurationManager.GetADGroupCorpProp("Test");

            //Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void Execute_IsPlayerExists_Success()
        {
            //Act
            long result = _customButtonConfigurationManager.IsPlayerExists("Test");

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class MenuManagerTest
    {
        #region Private Variables
        private MenuManager _menuManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _menuManager = new MenuManager();
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _menuManager = null;
        }
        #endregion

        [TestMethod]
        public void GetMenuDetails_Success()
        {
            //Act
            List<MenuDetailsInfo> actual = _menuManager.Get();
            
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }

        [TestMethod]
        public void getAccessMenu_Success()
        {
            //Act
            List<MenuDetailsInfo> actual = _menuManager.getAccessMenu("Test");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }
    }
}

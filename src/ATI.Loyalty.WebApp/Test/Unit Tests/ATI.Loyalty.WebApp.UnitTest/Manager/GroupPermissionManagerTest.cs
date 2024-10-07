using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class GroupPermissionManagerTest
    {
        #region Constants
        private const long ONE = 1;
        private const long ZERO = 0;
        private const string SQL_EXCEPTION = "SQL Exception";
        private const string EXCEPTION_SOURCE = "Moq";
        private const string EXCEPTION_TYPE = "System.Exception";
        #endregion

        #region Private Variables
        private GroupPermissionManager _eGroupPermissionManager = null;
        private Mock<IGroupPermissionDAL> _groupPermissionDal = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _groupPermissionDal = new Mock<IGroupPermissionDAL>();
            _eGroupPermissionManager = new GroupPermissionManager(_groupPermissionDal.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _groupPermissionDal = null;
            _eGroupPermissionManager = null;
        }
        #endregion

        [TestMethod]
        public void GetGroupPermission_Success()
        {
            //Set
            _groupPermissionDal.Setup(x => x.GetGroupPermission(It.IsAny<string>())).Returns(new GroupPermissionInfo() { LINKPLAYER = true });
            //Act
            GroupPermissionInfo actual = _eGroupPermissionManager.GetGroupPermission("Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.LINKPLAYER);
        }

        [TestMethod]
        public void GetGroupPermission_shouldShowNoPermission()
        {
            //Act
            GroupPermissionInfo actual = _eGroupPermissionManager.GetGroupPermission("Test");
           
            //Assert
            Assert.IsNull(actual);
        }

        [TestMethod]
        public void GetFilteredGroupPermissions_shouldShowNoPermission()
        {
            //Act
            GroupPermissionInfo actual = _eGroupPermissionManager.GetFilteredGroupPermissions("Test", true);

            //Assert
            Assert.IsNull(actual);
        }

        [TestMethod]
        public void GetFilteredGroupPermissions_shouldShowAllPermission()
        {
            //Act
            GroupPermissionInfo actual = _eGroupPermissionManager.GetFilteredGroupPermissions("Test", false);

            //Assert
            Assert.IsNull(actual);
        }

        [TestMethod]
        public void GetGroupPermissionRestricted_Success()
        {
            //Set
            _groupPermissionDal.Setup(x => x.GetGroupPermissionRestricted(It.IsAny<string>())).Returns(new GroupPermissionInfo() { LINKPLAYER = true });
            //Act
            GroupPermissionInfo actual = _eGroupPermissionManager.GetGroupPermissionRestricted("Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.LINKPLAYER);
        }

        [TestMethod]
        public void GetFunctionPermissionswithPwdComments_Success()
        {
            _groupPermissionDal.Setup(x => x.GetFunctionPermissionswithPwdComments(It.IsAny<string>())).Returns(new DataSet { });
            DataSet ds = null;
            ds = _eGroupPermissionManager.GetFunctionPermissionswithPwdComments("Test");
           
            Assert.IsNotNull(ds);
            Assert.AreEqual(0,ds.Tables.Count);
        }

    }
}

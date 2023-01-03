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
    public class LoginManagerTest
    {
        #region Private Variables
        private LoginManager _loginManager = null;
        private Mock<ILoginDAL> _loginDal = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _loginDal = new Mock<ILoginDAL>();
            _loginManager = new LoginManager(_loginDal.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _loginDal = null;
            _loginManager = null;
        }
        #endregion

        [TestMethod]
        public void GetADSettings_Success()
        {
            //set
            _loginDal.Setup(w => w.getADSettings()).Returns(new ADConfigSettingsInfo() { ADLoginName = "Test" });
            //Act
            ADConfigSettingsInfo actual = _loginManager.getADSettings();
            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ADLoginName);
        }

        [TestMethod]
        public void GetADDomains_Success()
        {
            //set
            _loginDal.Setup(w => w.getADDomains()).Returns(new DataSet());

            //Act
            DataSet actual = _loginManager.getADDomains();
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void USP_UC_L_OverrideLog_LoginResult_Success()
        {
            //set
            _loginDal.Setup(w => w.getADDomains()).Returns(new DataSet());

            try
            {
                //Act
                _loginManager.USP_UC_L_OverrideLog_LoginResult("Test", "Test", "Test", 1, "128.0.0.1");

                //Assert
                Assert.IsTrue(true);
            }
            catch
            {
                Assert.Fail();
            }
        }

        [TestMethod]
        public void GetADConfigSettingsInfo_Success()
        {
            //set
            _loginDal.Setup(w => w.getADSettingsDetails(It.IsAny<string>(), It.IsAny<string>())).Returns(new ADConfigSettingsInfo() { ADLoginName = "Test" });
            _loginDal.Setup(w => w.getADSettings()).Returns(new ADConfigSettingsInfo() { ADLoginName = "Test" });
            //Act
            ADConfigSettingsInfo actual = _loginManager.getADSettingsDetails("Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ADLoginName);
        }

        [TestMethod]
        public void GetADUserGroup_Success()
        {
            //set
            _loginDal.Setup(w => w.getADSettingsDetails(It.IsAny<string>(), It.IsAny<string>())).Returns(new ADConfigSettingsInfo() { ADLoginName = "Test" });
            _loginDal.Setup(w => w.getADSettings()).Returns(new ADConfigSettingsInfo() { ADLoginName = "Test" });
            //Act
            List<ActiveDirectoryGroupInfo> actual = _loginManager.getADUserGroup(new ADConfigSettingsInfo() { ADLoginName = "Test" }, "Test", "Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count>=0);
        }

        [TestMethod]
        public void GetADUserGroupByAuth_Success()
        {
            //set
            _loginDal.Setup(w => w.getADSettingsDetails(It.IsAny<string>(), It.IsAny<string>())).Returns(new ADConfigSettingsInfo() { ADLoginName = "Test" });
            _loginDal.Setup(w => w.getADSettings()).Returns(new ADConfigSettingsInfo() { ADLoginName = "Test" });
            //Act
            string actual = _loginManager.getADUserGroupByAuth("Test");
            //Assert
            Assert.AreEqual(string.Empty, actual);
        }
        //TODO
        //Commenting UT for now will fix it separately

        //[TestMethod]
        //public void GetUserLogin_Success()
        //{
        //    //set
        //    _loginDal.Setup(w => w.getADSettingsDetails(It.IsAny<string>(), It.IsAny<string>())).Returns(new ADConfigSettingsInfo() { ADLoginName = "Test" });
        //    _loginDal.Setup(w => w.getADSettings()).Returns(new ADConfigSettingsInfo() { ADLoginName = "Test" });
        //    //Act
        //    IList<UserLoginDataStore> actual = _loginManager.GetUserLogin();
        //    //Assert
        //    Assert.IsNotNull(actual);
        //    Assert.AreEqual(true, actual.Count >= 0);
        //}
    }
}

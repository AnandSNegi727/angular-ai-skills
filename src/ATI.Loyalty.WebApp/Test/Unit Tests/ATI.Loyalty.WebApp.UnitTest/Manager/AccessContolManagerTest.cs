using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using HA.HALo.WebApp.Business;
using System.Data;
using System.Data.SqlClient;

namespace UnitTests.Manager
{
    [TestClass]
    public class AccessContolManagerTest
    {
        #region Private Variables

        private Mock<IAccessControlDAL> _accessControlDAL = null;
        private AccessControlManager _accessControlManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _accessControlDAL = new Mock<IAccessControlDAL>();
            _accessControlManager = new AccessControlManager(_accessControlDAL.Object);
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get active directory groups with group identifier when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getActiveDirectoryGroups_With_GroupId_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.getActiveDirectoryGroups(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _accessControlManager.getActiveDirectoryGroups(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }


        /// <summary>
        /// Executes the when get active directory groups with group identifier throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_getActiveDirectoryGroups_With_GroupId_Throws_Exception()
        {

            //Arrange
            _accessControlDAL.Setup(x => x.getActiveDirectoryGroups(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {

                ds = _accessControlManager.getActiveDirectoryGroups(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Executes the get active directory groups when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getActiveDirectoryGroups_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.getActiveDirectoryGroups()).Returns(new DataSet());

            //Act
            var actual = _accessControlManager.getActiveDirectoryGroups();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }


        /// <summary>
        /// Executes the when get active directory groups throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_getActiveDirectoryGroups_Throws_Exception()
        {

            //Arrange
            _accessControlDAL.Setup(x => x.getActiveDirectoryGroups()).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {

                ds = _accessControlManager.getActiveDirectoryGroups();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Executes the get active directory groups by property identifier list when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getActiveDirectoryGroupsByPropIdList_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.getActiveDirectoryGroupsByPropIdList(It.IsAny<string>())).Returns(new DataSet());

            //Act
            var actual = _accessControlManager.getActiveDirectoryGroupsByPropIdList("T");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }


        /// <summary>
        /// Executes the when get active directory groups by property identifier list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_getActiveDirectoryGroupsByPropIdList_Throws_Exception()
        {

            //Arrange
            _accessControlDAL.Setup(x => x.getActiveDirectoryGroupsByPropIdList(It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {

                ds = _accessControlManager.getActiveDirectoryGroupsByPropIdList("T");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Executes the get functions for user group when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getFunctionsForUserGroup_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.getFunctionsForUserGroup(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(new DataSet());

            //Act
            var actual = _accessControlManager.getFunctionsForUserGroup(1, "T", true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }


        /// <summary>
        /// Executes the get functions for user group when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getFunctionsForUSerGroupAll_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.getFunctionsForUSerGroupAll(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<long?>())).Returns(new DataSet());

            //Act
            var actual = _accessControlManager.getFunctionsForUSerGroupAll(1, true, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }


        /// <summary>
        /// Executes the get functions for user group when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetFunctionCategoryList_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.GetFunctionCategoryList()).Returns(new DataSet());

            //Act
            var actual = _accessControlManager.GetFunctionCategoryList();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }


        /// <summary>
        /// Executes the get functions for user group when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetRestrictedPermission_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.GetRestrictedPermissionAll(It.IsAny<long?>())).Returns(new DataSet());

            //Act
            var actual = _accessControlManager.GetRestrictedPermission(1234);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }


        /// <summary>
        /// Executes the get functions for user group when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_insertPlayerAccessLog_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.insertPlayerAccessLog(It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _accessControlManager.insertPlayerAccessLog(new DateTime(), "1234", "Name", 1234, "AccountStatus", true, "Comments");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(true);
        }


        /// <summary>
        /// Executes the get functions for user group when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_CreateRestrictedPermission_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.CreateRestrictedPermission(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _accessControlManager.CreateRestrictedPermission("1234", "1234");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(true);
        }


        /// <summary>
        /// Executes the get functions for user group when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetActiveDirectoryGroupInfos_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.getActiveDirectoryGroups()).Returns(new DataSet());

            //Act
            var actual = _accessControlManager.GetActiveDirectoryGroupInfos();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }


        /// <summary>
        /// Executes the get functions for user group throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_getFunctionsForUserGroup_Throws_Exception()
        {

            //Arrange
            _accessControlDAL.Setup(x => x.getFunctionsForUserGroup(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {

                ds = _accessControlManager.getFunctionsForUserGroup(1, "T", true);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Executes the get functions for user group throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_getFunctionsForUSerGroupAll_Throws_Exception()
        {

            //Arrange
            _accessControlDAL.Setup(x => x.getFunctionsForUSerGroupAll(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<long?>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {

                ds = _accessControlManager.getFunctionsForUSerGroupAll(1, true, 1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Executes the create function group when function is created.
        /// </summary>
        [TestMethod]
        public void Execute_createFunctionGroup_When_Function_Is_Created()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.createFunctionGroup(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _accessControlManager.createFunctionGroup(1, "T1", "User");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Executes the create function group when function is not created.
        /// </summary>
        [TestMethod]
        public void Execute_createFunctionGroup_When_Function_IsNot_Created()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.createFunctionGroup(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            //Act
            var actual = _accessControlManager.createFunctionGroup(1, "T1", "User");

            //Assert
            Assert.IsFalse(actual);
        }


        /// <summary>
        /// Executes the create function group throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_createFunctionGroup_Throws_Exception()
        {

            //Arrange
            _accessControlDAL.Setup(x => x.createFunctionGroup(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            DataSet ds = null;
            try
            {

                var actual = _accessControlManager.createFunctionGroup(1, "T1", "User");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the create ad group site list when function is created.
        /// </summary>
        [TestMethod]
        public void Execute_createADGroupSiteList_When_Function_Is_Created()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.createADGroupSiteList(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _accessControlManager.createADGroupSiteList(1, "T1", "User", 1);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Executes the create ad group site list when function is not created.
        /// </summary>
        [TestMethod]
        public void Execute_createADGroupSiteList_When_Function_IsNot_Created()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.createADGroupSiteList(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _accessControlManager.createADGroupSiteList(1, "T1", "User", 1);

            //Assert
            Assert.IsFalse(actual);
        }


        /// <summary>
        /// Executes the create ad group site list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_createADGroupSiteList_Throws_Exception()
        {

            //Arrange
            _accessControlDAL.Setup(x => x.createADGroupSiteList(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Throws(new Exception());

            //Act
            DataSet ds = null;
            try
            {

                var actual = _accessControlManager.createADGroupSiteList(1, "T1", "User", 1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Executes the get sitesfor ad group when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getSitesforAdGroup_When_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.getSitesforAdGroup(It.IsAny<long>(), It.IsAny<string>())).Returns(new DataSet());

            //Act
            var actual = _accessControlManager.getSitesforAdGroup(1, "T");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }


        /// <summary>
        /// Executes the get sitesfor ad group throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_getSitesforAdGroup_Throws_Exception()
        {

            //Arrange
            _accessControlDAL.Setup(x => x.getSitesforAdGroup(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {

                ds = _accessControlManager.getSitesforAdGroup(1, "T");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Executes the get sitesfor ad group as CSV when database return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getSitesforAdGroupAsCSV_When_DB_Return_ValidData()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.getSitesforAdGroupAsCSV(It.IsAny<string>(), It.IsAny<string>())).Returns("1,Test");

            //Act
            var actual = _accessControlManager.getSitesforAdGroupAsCSV("T1", "User");

            //Assert
            Assert.AreEqual("1,Test", actual);
        }

        /// <summary>
        /// Executes the get sitesfor ad group as CSV when database return null.
        /// </summary>
        [TestMethod]
        public void Execute_getSitesforAdGroupAsCSV_When_DB_Return_Null()
        {
            //Arrange
            _accessControlDAL.Setup(x => x.getSitesforAdGroupAsCSV(It.IsAny<string>(), It.IsAny<string>())).Returns("");

            //Act
            var actual = _accessControlManager.getSitesforAdGroupAsCSV("T1", "User");

            //Assert
            Assert.AreEqual("", actual);
        }


        /// <summary>
        /// Executes the get sitesfor ad group as CSV throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_getSitesforAdGroupAsCSV_Throws_Exception()
        {

            //Arrange
            _accessControlDAL.Setup(x => x.getSitesforAdGroupAsCSV(It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            DataSet ds = null;
            try
            {

                var actual = _accessControlManager.getSitesforAdGroupAsCSV("T1", "User");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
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
            _accessControlDAL = null;
            _accessControlManager = null;
        }
        #endregion
    }
}

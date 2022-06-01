using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using Moq;
using System.Data;
using System.Collections.Generic;
using ATI.Loyalty.WebApp.Entity;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class UserSessionManagerTest
    {
        #region Private Variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<IUserSessionDAL> _userSessionDal = null;
        /// <summary>
        /// The configuration ad group manager
        /// </summary>
        private UserSessionManager _userSessionManager = null;
        #endregion

        #region Private constants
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
            _userSessionDal = new Mock<IUserSessionDAL>();
            _userSessionManager = new UserSessionManager(_userSessionDal.Object);

        }

        #endregion

        #region Test Methods
        /// <summary>
        /// Executes the when log user session returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_LogUserSession_Returns_ValidData()
        {
            //Arrange
            _userSessionDal.Setup(fake => fake.LogUserSession(It.IsAny<UserSessionInfo>())).Returns(1);

            //Act
            long result = -1;
            result = _userSessionManager.LogUserSession(new UserSessionInfo { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes the when log user session throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_LogUserSession_Throws_SystemException_Error()
        {
            //Arrange 
            _userSessionDal.Setup(fake => fake.LogUserSession(It.IsAny<UserSessionInfo>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _userSessionManager.LogUserSession(new UserSessionInfo { });
            }

            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when log out user session returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_LogOutUserSession_Returns_True()
        {
            //Arrange
            _userSessionDal.Setup(fake => fake.LogOutUserSession(It.IsAny<UserSessionInfo>())).Returns(true);

            //Act
            bool result = false;
            result = _userSessionManager.LogOutUserSession(new UserSessionInfo { });

            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when log out user session throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_LogOutUserSession_Throws_SystemException_Error()
        {
            //Arrange 
            _userSessionDal.Setup(fake => fake.LogOutUserSession(It.IsAny<UserSessionInfo>())).Throws(new Exception { });
            //Act
            bool result = false;
            try
            {
                result = _userSessionManager.LogOutUserSession(new UserSessionInfo { });
            }

            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, result);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when is session alive returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_isSessionAlive_Returns_True()
        {
            //Arrange
            _userSessionDal.Setup(fake => fake.isSessionAlive(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);

            //Act
            bool result = false;
            result = _userSessionManager.isSessionAlive(string.Empty, string.Empty, string.Empty);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when is session alive throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_isSessionAlive_Throws_SystemException_Error()
        {
            //Arrange 
            _userSessionDal.Setup(fake => fake.isSessionAlive(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception { });

            //Act
            bool result = false;
            try
            {
                result = _userSessionManager.isSessionAlive(string.Empty, string.Empty, string.Empty);

            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, result);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when ad group validate global returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_ADGroupValidateGlobal_Returns_True()
        {
            //Arrange
            _userSessionDal.Setup(fake => fake.ADGroupValidateGlobal(It.IsAny<string>())).Returns(true);

            //Act
            bool result = false;
            result = _userSessionManager.ADGroupValidateGlobal(string.Empty);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when ad group validate global throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_ADGroupValidateGlobal_Throws_SystemException_Error()
        {
            //Arrange 
            _userSessionDal.Setup(fake => fake.ADGroupValidateGlobal(It.IsAny<string>())).Throws(new Exception { });
            //Act
            bool result = false;
            try
            {
                result = _userSessionManager.ADGroupValidateGlobal(string.Empty);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, result);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when ad group user property access returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_ADGroupUserPropertyAccess_Returns_ValidData()
        {
            //Arrange
            _userSessionDal.Setup(fake => fake.ADGroupUserPropertyAccess(It.IsAny<string>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _userSessionManager.ADGroupUserPropertyAccess(string.Empty);

            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when ad group user property access throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_ADGroupUserPropertyAccess_Throws_SystemException_Error()
        {
            //Arrange 
            _userSessionDal.Setup(fake => fake.ADGroupUserPropertyAccess(It.IsAny<string>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _userSessionManager.ADGroupUserPropertyAccess(string.Empty);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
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
            _userSessionDal = null;
            _userSessionManager = null;
        }
        #endregion
    }
}

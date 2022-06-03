using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class SystemMessageManagerTest
    {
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
        #region Private variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<ISystemMessageDAL> _dbop = null;

        /// <summary>
        /// The system Manager
        /// </summary>
        private SystemMessageManager _systemMessageManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dbop = new Mock<ISystemMessageDAL>();
            _systemMessageManager = new SystemMessageManager(_dbop.Object);
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dbop = null;
            _systemMessageManager = null;
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get system message details success.
        /// </summary>
        [TestMethod]
        public void Execute_GetSystemMessageDetails_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetSystemMessageDetails()).Returns(new DataSet { });

            //Act
            DataSet dsResult = _systemMessageManager.GetSystemMessageDetails();

            //Assert
            Assert.IsNotNull(dsResult);
            Assert.AreEqual(0, dsResult.Tables.Count);

        }

        /// <summary>
        /// Executes the get system message details error.
        /// </summary>
        [TestMethod]
        public void Execute_GetSystemMessageDetails_Error()
        {
            //Arrange
            DataSet dsResult = null;
            _dbop.Setup(fake => fake.GetSystemMessageDetails()).Throws(new Exception { });

            try
            {
                //Act
                dsResult = _systemMessageManager.GetSystemMessageDetails();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, dsResult);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get message type information success.
        /// </summary>
        [TestMethod]
        public void Execute_GetMessageTypeInfo_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetMessageTypeInfo()).Returns(new DataSet { });

            //Act
            DataSet dsResult = _systemMessageManager.GetMessageTypeInfo();

            //Assert
            Assert.IsNotNull(dsResult);
            Assert.AreEqual(0, dsResult.Tables.Count);

        }

        /// <summary>
        /// Executes the get message type information error.
        /// </summary>
        [TestMethod]
        public void Execute_GetMessageTypeInfo_Error()
        {
            //Arrange
            DataSet dsResult = null;
            _dbop.Setup(fake => fake.GetMessageTypeInfo()).Throws(new Exception { });

            try
            {
                //Act
                dsResult = _systemMessageManager.GetMessageTypeInfo();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, dsResult);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the update system message success.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateSystemMessage_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.UpdateSystemMessageDetails(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(1);

            //Act
            int result = _systemMessageManager.UpdateSystemMessage(0, 0, string.Empty, 0, 0, string.Empty, string.Empty, false);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(result, 1);

        }

        /// <summary>
        /// Executes the update system message error.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateSystemMessage_Error()
        {
            //Arrange
            int result = -1;
            _dbop.Setup(fake => fake.UpdateSystemMessageDetails(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(1);

            try
            {
                //Act
                result = _systemMessageManager.UpdateSystemMessage(0, 0, string.Empty, 0, 0, string.Empty, string.Empty, false);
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
        /// Executes the insert system message details error.
        /// </summary>
        [TestMethod]
        public void Execute_InsertSystemMessageDetails_Error()
        {
            //Arrange

            _dbop.Setup(fake => fake.InsertSystemMessageDetails(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()));

            try
            {
                //Act
                _systemMessageManager.InsertSystemMessageDetails(0, 0, string.Empty, 0, 0, string.Empty, string.Empty, false);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }
        #endregion
    }
}

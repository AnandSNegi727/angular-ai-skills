using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using HA.HALo.WebApp.BUSINESS;
using System.Data;
using BUSINESS.Manager;
using System.Collections.Generic;
using static BUSINESS.DAL.BulkBalanceExpirationDAL;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class BulkBalanceExpirationManagerTest
    {
        #region Private Variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<IBulkBalanceExpirationDAL> _bulkBalanceExpirationDAL = null;
        /// <summary>
        /// The configuration ad group manager
        /// </summary>
        private BulkBalanceExpirationManager _bulkBalanceExpirationManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _bulkBalanceExpirationDAL = new Mock<IBulkBalanceExpirationDAL>();
            _bulkBalanceExpirationManager = new BulkBalanceExpirationManager(_bulkBalanceExpirationDAL.Object);
        }

        #endregion

        #region Test Method
        [TestMethod]
        public void Execute_When_BulkInsertUniversalIds_Returns_ValidData()
        {
            //Arrange
            _bulkBalanceExpirationDAL.Setup(fake => fake.BulkInsertUniversalIds(It.IsAny<DataTable>(), It.IsAny<DateTimeOffset>(), It.IsAny<long>())).Returns(1);

            //Act
            int result = _bulkBalanceExpirationManager.BulkInsertUniversalIds(new DataTable(), new DateTimeOffset(), 1);
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void Execute_When_GetRunId_Returns_ValidData()
        {
            //Arrange
            _bulkBalanceExpirationDAL.Setup(fake => fake.GetRunId(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(1);

            //Act
            var result = _bulkBalanceExpirationManager.GetRunId("Moq", 2567, "Moq", 2567);
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void Execute_When_UpdateBulkUIds_Returns_ValidData()
        {
            //Arrange
            _bulkBalanceExpirationDAL.Setup(fake => fake.UpdateBulkUIds(It.IsAny<long>(),
                                                                        It.IsAny<List<short>>(),
                                                                        It.IsAny<int>(),
                                                                        It.IsAny<long>(),
                                                                        It.IsAny<short>(),
                                                                        It.IsAny<bool>()))
                                    .Returns(1);

            //Act
            var result = _bulkBalanceExpirationManager.UpdateBulkUIds(2567, null, 2567, 2567, 2567, true);
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void Execute_When_GetErrorCount_Returns_ValidData()
        {
            //Arrange
            _bulkBalanceExpirationDAL.Setup(fake => fake.GetErrorCount(It.IsAny<long>())).Returns((List<BulkErrors>)null);

            //Act
            var result = _bulkBalanceExpirationManager.GetErrorCount(2567);
            //Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void Execute_When_GetErrorLogs_Returns_ValidData()
        {
            //Arrange
            _bulkBalanceExpirationDAL.Setup(fake => fake.GetRunId(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(1);

            //Act
            var result = _bulkBalanceExpirationManager.GetRunId("Moq", 2567, "Moq", 2567);
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _bulkBalanceExpirationDAL = null;
            _bulkBalanceExpirationManager = null;
        }
        #endregion
    }
}

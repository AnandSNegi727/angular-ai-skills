using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using HALo.SideCar.Business;
using HALo.SideCar.Service;
using HALo.SideCar.Entity;
using System.Collections.Generic;
using HALo.SideCar.Business.Interface;
using System;

namespace HALo.Test.SideCar.Service
{
    /// <summary> 
    /// Unit Test Cases for Side Car Service
    /// </summary>
    [TestClass]
    public class HALoSideCarServiceTest
    {
        #region Private Variables
        /// <summary>
        /// The data access layer
        /// </summary>
        private Mock<IHALoSideCarDataAccess> _dataAccessLayer = null;
        /// <summary>
        /// The side car service
        /// </summary>
        private HALoSideCarService _sideCarService = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dataAccessLayer = new Mock<IHALoSideCarDataAccess>();

            bool actionWasInvoked = false;
            Action<ErrorLogInfo> logAction = x => actionWasInvoked = true;
            HALoSideCarDataAccess.LogError = logAction;

            _sideCarService = new HALoSideCarService(_dataAccessLayer.Object);
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dataAccessLayer = null;
            _sideCarService = null;
        }
        #endregion

        #region Test Methods
        /// <summary>
        /// Executes the when get point transaction details returns valid transactions.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPointTransactionDetails_Returns_ValidTransactions()
        {
            //Arrange
            List<PointDetailInfo> pointTransaction = new List<PointDetailInfo>(){
                    new PointDetailInfo() {
                        TransactionID=1,
                        Amount=10,
                        PropertyID=1
                    }
                };
            _dataAccessLayer.Setup(fake => fake.GetPointTransactionDetails(It.IsAny<long>())).Returns(pointTransaction);

            //Act
            List<PointDetailInfo> transaction = _sideCarService.GetPointTransactionDetails(0);

            //Assert
            Assert.AreEqual(1, transaction[0].TransactionID);
        }

        /// <summary>
        /// Executes the when get point transaction details returns no transactions.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPointTransactionDetails_Returns_NoTransactions()
        {
            //Arrange
            List<PointDetailInfo> pointTransaction = new List<PointDetailInfo>();
            _dataAccessLayer.Setup(fake => fake.GetPointTransactionDetails(It.IsAny<long>())).Returns(pointTransaction);

            //Act
            List<PointDetailInfo> transaction = _sideCarService.GetPointTransactionDetails(0);

            //Assert
            Assert.AreEqual(0, transaction.Count);
        }

        /// <summary>
        /// Executes the when get point transaction details throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPointTransactionDetails_ThrowsError()
        {
            //Arrange
            List<PointDetailInfo> pointTransaction = new List<PointDetailInfo>();

            _dataAccessLayer.Setup(fake => fake.GetPointTransactionDetails(It.IsAny<long>())).Throws(new Exception { });

            //Act
            List<PointDetailInfo> transaction = _sideCarService.GetPointTransactionDetails(0);

            //Assert
            Assert.AreEqual(0, transaction.Count);
        }

        /// <summary>
        /// Executes the when void point transaction details returns success.
        /// </summary>
        [TestMethod]
        public void Execute_When_VoidPointTransactionDetails_Returns_Success()
        {
            //Arrange
            _dataAccessLayer.Setup(fake => fake.VoidPointTransactions(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<Decimal>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);

            //Act
            bool success = _sideCarService.VoidPointTransactions(0, 0, 0, 0, DateTime.Now, string.Empty, string.Empty, string.Empty, string.Empty);

            //Assert
            Assert.AreEqual(true, success);
        }

        /// <summary>
        /// Executes the when void point transaction details throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_VoidPointTransactionDetails_ThrowsError()
        {
            //Arrange
            List<PointDetailInfo> pointTransaction = new List<PointDetailInfo>();

            _dataAccessLayer.Setup(fake => fake.VoidPointTransactions(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<Decimal>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception { });

            //Act
            bool success = _sideCarService.VoidPointTransactions(0, 0, 0, 0, DateTime.Now, string.Empty, string.Empty, string.Empty, string.Empty);

            //Assert
            Assert.AreEqual(false, success);
        }
        #endregion
    }
}

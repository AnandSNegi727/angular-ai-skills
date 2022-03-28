using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class ExcessiveCoinRatingManagerTest
    {
        #region Constants
        private const int ONE = 1;
        private const int ZERO = 0;
        private const string SQL_EXCEPTION = "SQL Exception";
        private const string EXCEPTION_SOURCE = "Moq";
        private const string EXCEPTION_TYPE = "System.Exception";
        #endregion

        #region Private Variables
        private Mock<IExcessiveCoinRatingDAL> _excessiveCoinRatingDAL = null;
        private ExcessiveCoinRatingManager _excessiveCoinRatingManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _excessiveCoinRatingDAL = new Mock<IExcessiveCoinRatingDAL>();
            _excessiveCoinRatingManager = new ExcessiveCoinRatingManager(_excessiveCoinRatingDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _excessiveCoinRatingDAL = null;
            _excessiveCoinRatingManager = null;
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Get All Excessive Coin success.
        /// </summary>
        [TestMethod]
        public void GetAllExcessiveCoin_Success()
        {
            //Arrange
            _excessiveCoinRatingDAL.Setup(x => x.GetAllExcessiveCoin(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>())).Returns(new List<UC_PL_RatingSlotGameException>() { new UC_PL_RatingSlotGameException() { } });

            //Act
            var actual = _excessiveCoinRatingManager.GetAllExcessiveCoin(ONE, ONE, string.Empty, null, null, null, null, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Get All Excessive Coin error.
        /// </summary>
        [TestMethod]
        public void GetAllExcessiveCoin_Error()
        {
            //Arrange
            _excessiveCoinRatingDAL.Setup(x => x.GetAllExcessiveCoin(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception(SQL_EXCEPTION));

            List<UC_PL_RatingSlotGameException> actual = null;
            try
            {
                //Act
                actual = _excessiveCoinRatingManager.GetAllExcessiveCoin(ONE, ONE, string.Empty, null, null, null, null, null);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Get All Exception Rating success.
        /// </summary>
        [TestMethod]
        public void GetAllExceptionRating_Success()
        {
            //Arrange
            _excessiveCoinRatingDAL.Setup(x => x.GetAllExceptionRating(It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>())).Returns(new List<UC_PL_RatingSlotGameException>() { new UC_PL_RatingSlotGameException() { } });

            //Act
            var actual = _excessiveCoinRatingManager.GetAllExceptionRating(string.Empty, null, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Get All Exception Rating error.
        /// </summary>
        [TestMethod]
        public void GetAllExceptionRating_Error()
        {
            //Arrange
            _excessiveCoinRatingDAL.Setup(x => x.GetAllExceptionRating(It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>())).Throws(new Exception(SQL_EXCEPTION));

            List<UC_PL_RatingSlotGameException> actual = null;
            try
            {
                //Act
                actual = _excessiveCoinRatingManager.GetAllExceptionRating(string.Empty, null, null);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Get All Ignored Exception Rating success.
        /// </summary>
        [TestMethod]
        public void GetAllIgnoredExceptionRating_Success()
        {
            //Arrange
            _excessiveCoinRatingDAL.Setup(x => x.GetAllIgnoredExceptionRating(It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>())).Returns(new List<UC_PL_RatingSlotGameException>() { new UC_PL_RatingSlotGameException() { } });

            //Act
            var actual = _excessiveCoinRatingManager.GetAllIgnoredExceptionRating(string.Empty, null, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Get All Ignored ExceptionRating error.
        /// </summary>
        [TestMethod]
        public void GetAllIgnoredExceptionRating_Error()
        {
            //Arrange
            _excessiveCoinRatingDAL.Setup(x => x.GetAllIgnoredExceptionRating(It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>())).Throws(new Exception(SQL_EXCEPTION));

            List<UC_PL_RatingSlotGameException> actual = null;
            try
            {
                //Act
                actual = _excessiveCoinRatingManager.GetAllIgnoredExceptionRating(string.Empty, null, null);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Get All Bind Rating Exception Coin By Key success
        /// </summary>
        [TestMethod]
        public void BindRatingExceptionCoinByKey_Success()
        {
            //Arrange
            _excessiveCoinRatingDAL.Setup(x => x.BindRatingExceptionCoinByKey(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _excessiveCoinRatingManager.BindRatingExceptionCoinByKey(ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Get All Bind Rating Exception Coin By Key error
        /// </summary>
        [TestMethod]
        public void BindRatingExceptionCoinByKey_Error()
        {
            //Arrange
            _excessiveCoinRatingDAL.Setup(x => x.BindRatingExceptionCoinByKey(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _excessiveCoinRatingManager.BindRatingExceptionCoinByKey(ONE);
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
        /// Update Exception Status success
        /// </summary>
        [TestMethod]
        public void UpdateExceptionStatus_Success()
        {
            //Arrange
            _excessiveCoinRatingDAL.Setup(x => x.UpdateExceptionStatus(It.IsAny<DataTable>(), It.IsAny<string>(), It.IsAny<string>())).Returns(new DataSet());

            //Act
            var actual = _excessiveCoinRatingManager.UpdateExceptionStatus(null, string.Empty, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Update Exception Status rror
        /// </summary>
        [TestMethod]
        public void UpdateExceptionStatus_Error()
        {
            //Arrange
            _excessiveCoinRatingDAL.Setup(x => x.UpdateExceptionStatus(It.IsAny<DataTable>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _excessiveCoinRatingManager.UpdateExceptionStatus(null, string.Empty, string.Empty);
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
    }
}

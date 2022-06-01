using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Manager
{

    [TestClass]
    public class TierInfoManagerTest
    {
        #region Private Variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<ITierInfoDal> _tierInfoDal = null;

        /// <summary>
        /// The tier information manager
        /// </summary>
        private TierInfoManager _tierInfoManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _tierInfoDal = new Mock<ITierInfoDal>();
            _tierInfoManager = new TierInfoManager(_tierInfoDal.Object);
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get tier progress information runs with no error.
        /// </summary>
        [TestMethod]
        public void Execute_GetTierProgressInfo_Runs_With_NoError()
        {
            //Arrange
            _tierInfoDal.Setup(fake => fake.GetTierProgressInfo(It.IsAny<long>(), It.IsAny<int>())).Returns(new DataSet());

            //Act
            var actual = _tierInfoManager.GetTierProgressInfo(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(new DataSet().Tables.Count, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the get tier progress information runs with null data set return.
        /// </summary>
        [TestMethod]
        public void Execute_GetTierProgressInfo_Runs_With_Null_DataSet_Return()
        {
            //Arrange
            DataSet expected = null;
            _tierInfoDal.Setup(fake => fake.GetTierProgressInfo(It.IsAny<long>(), It.IsAny<int>())).Returns(expected);

            //Act
            var actual = _tierInfoManager.GetTierProgressInfo(1, 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Executes the get tier progress information runs with throw exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetTierProgressInfo_Runs_With_Throw_Exception()
        {
            //Arrange
            _tierInfoDal.Setup(fake => fake.GetTierProgressInfo(It.IsAny<long>(), It.IsAny<int>())).Throws(new Exception("Error in Get Tier Progress Info"));

            try
            {
                //Act
                _tierInfoManager.GetTierProgressInfo(1, 1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.IsNotNull(ex);
                Assert.AreEqual("Error in Get Tier Progress Info", ex.Message);
            }
        }

        /// <summary>
        /// Executes the insert tier image information runs with no error.
        /// </summary>
        [TestMethod]
        public void Execute_InsertTierImageInfo_Runs_With_NoError()
        {
            //Arrange
            _tierInfoDal.Setup(fake => fake.InsertTierImageInfo(It.IsAny<TierImageInfo>())).Returns(1);

            //Act
            var actual = _tierInfoManager.InsertTierImageInfo(It.IsAny<TierImageInfo>());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the insert tier image information runs with zero return.
        /// </summary>
        [TestMethod]
        public void Execute_InsertTierImageInfo_Runs_With_Zero_Return()
        {
            //Arrange
            _tierInfoDal.Setup(fake => fake.InsertTierImageInfo(It.IsAny<TierImageInfo>())).Returns(0);

            //Act
            var actual = _tierInfoManager.InsertTierImageInfo(It.IsAny<TierImageInfo>());

            //Assert
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
        }

        /// <summary>
        /// Executes the insert tier image information runs with throw exception.
        /// </summary>
        [TestMethod]
        public void Execute_InsertTierImageInfo_Runs_With_Throw_Exception()
        {
            //Arrange
            _tierInfoDal.Setup(fake => fake.InsertTierImageInfo(It.IsAny<TierImageInfo>())).Throws(new Exception("Error in Insert Tier Image Info"));

            try
            {
                //Act
                _tierInfoManager.GetTierProgressInfo(1, 1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.IsNotNull(ex);
                Assert.AreEqual("Error in Insert Tier Image Info", ex.Message);
            }
        }

        /// <summary>
        /// Executes the get tier image information runs with no error.
        /// </summary>
        [TestMethod]
        public void Execute_GetTierImageInfo_Runs_With_NoError()
        {
            //Arrange
            _tierInfoDal.Setup(fake => fake.GetTierImageInfoByTierID(It.IsAny<long>())).Returns(new TierImageInfo()
            {
                Active = true,
                ID = 1,
                TierID = 1,
                CreatedBy = DateTime.Now.ToShortDateString(),
                UpdatedBy =
                DateTime.Now.ToShortDateString()
            });

            //Act
            var actual = _tierInfoManager.GetTierImageInfoByTierID(It.IsAny<long>());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Active);
            Assert.AreEqual(1, actual.ID);
            Assert.AreEqual(1, actual.TierID);
            Assert.AreEqual(DateTime.Now.ToShortDateString(), actual.CreatedBy);
            Assert.AreEqual(DateTime.Now.ToShortDateString(), actual.UpdatedBy);
        }

        /// <summary>
        /// Executes the get tier image information runs with zero return.
        /// </summary>
        [TestMethod]
        public void Execute_GetTierImageInfo_Runs_With_Zero_Return()
        {
            //Arrange
            TierImageInfo expected = null;
            _tierInfoDal.Setup(fake => fake.GetTierImageInfoByTierID(It.IsAny<long>())).Returns(expected);

            //Act
            var actual = _tierInfoManager.GetTierImageInfoByTierID(It.IsAny<long>());

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Executes the get tier image information runs with throw exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetTierImageInfo_Runs_With_Throw_Exception()
        {
            //Arrange
            _tierInfoDal.Setup(fake => fake.GetTierImageInfoByTierID(It.IsAny<long>())).Throws(new Exception("Error in Get Tier Image Info"));

            try
            {
                //Act
                _tierInfoManager.GetTierImageInfoByTierID(It.IsAny<long>());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.IsNotNull(ex);
                Assert.AreEqual("Error in Get Tier Image Info", ex.Message);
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
            _tierInfoDal = null;
            _tierInfoManager = null;
        }
        #endregion
    }
}

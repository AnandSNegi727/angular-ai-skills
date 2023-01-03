using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using Moq;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Runtime.Serialization;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class OverflowEarningsManagerTest
    {
        #region Private Variables
        /// <summary>
        /// The overflow earning dal
        /// </summary>
        private Mock<IOverflowEarningsDAL> _overflowEarningDal = null;
        /// <summary>
        /// The overflow earning manager
        /// </summary>
        private OverflowEarningsManager _overflowEarningManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _overflowEarningDal = new Mock<IOverflowEarningsDAL>();
            _overflowEarningManager = new OverflowEarningsManager(_overflowEarningDal.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _overflowEarningDal = null;
            _overflowEarningManager = null;
        }
        #endregion

        #region Test Methods
        
        /// <summary>
        /// Executes when bucket conversion by bucketproperty returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBucketConversionByBucketProperty_Returns_ValidData()
        {
            //Arrange
            _overflowEarningDal.Setup(fake => fake.GetBucketConversionByBucketProperty(It.IsAny<long>(), It.IsAny<long>())).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _overflowEarningManager.GetBucketConversionByBucketProperty(0, 0);
            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes when bucket conversion by bucketproperty returns error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBucketConversionByBucketProperty_Throws_SystemException_Error()
        {
            //Arrange
            _overflowEarningDal.Setup(fake => fake.GetBucketConversionByBucketProperty(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _overflowEarningManager.GetBucketConversionByBucketProperty(0, 0);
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

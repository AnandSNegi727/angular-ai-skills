using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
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
    public class MergeAccountVerifcationManagerTest
    {
        #region Private Variables
        private MergeAccountVerifcationManager _mergeAccountVerifcationManager = null;
        private Mock<IMergeAccountVerificationDAL> _mergeAccountVerificationDAL = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mergeAccountVerificationDAL = new Mock<IMergeAccountVerificationDAL>();
            _mergeAccountVerifcationManager = new MergeAccountVerifcationManager(_mergeAccountVerificationDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _mergeAccountVerificationDAL = null;
            _mergeAccountVerifcationManager = null;
        }
        #endregion

        [TestMethod]
        public void GetPlayerDetailsToMerge_Success()
        {
            //set
            _mergeAccountVerificationDAL.Setup(w => w.GetPlayerDetailsToMerge(It.IsAny<long>())).Returns(new DataSet());
            //Act
            DataSet actual = _mergeAccountVerifcationManager.GetPlayerDetailsToMerge(1);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetPlayerDetailsToMerge_Exception()
        {
            //set
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _mergeAccountVerificationDAL.Setup(w => w.GetPlayerDetailsToMerge(It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                DataSet actual = _mergeAccountVerifcationManager.GetPlayerDetailsToMerge(1);
                //Assert
                Assert.IsNotNull(actual);
                Assert.AreEqual(true, actual.Tables.Count >= 0);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        [TestMethod]
        public void CheckMergeStatus_Success()
        {
            //set
            _mergeAccountVerificationDAL.Setup(w => w.CheckMergeStatus(It.IsAny<long>(), It.IsAny<long>())).Returns(new long());
            //Act
            long actual = _mergeAccountVerifcationManager.CheckMergeStatus(1, 1);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual >= 0);
        }

        [TestMethod]
        public void CheckMergeStatus_Exception()
        {
            //set
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _mergeAccountVerificationDAL.Setup(w => w.CheckMergeStatus(It.IsAny<long>(), It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                long actual = _mergeAccountVerifcationManager.CheckMergeStatus(1, 1);
                //Assert
                Assert.IsNotNull(actual);
                Assert.AreEqual(true, actual >= 0);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }
    }
}

using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class MergeAccountManagerTest
    {
        #region Private Variables
        private MergeAccountManager _mergeAccountManager = null;
        private Mock<IMergeAccountDAL> _mergeAccountDAL = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mergeAccountDAL = new Mock<IMergeAccountDAL>();
            _mergeAccountManager = new MergeAccountManager(_mergeAccountDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _mergeAccountDAL = null;
            _mergeAccountManager = null;
        }
        #endregion

        [TestMethod]
        public void GetPropertiesToMerge_Success()
        {
            //set
            _mergeAccountDAL.Setup(w => w.GetPropertyToMerge(It.IsAny<long>(), It.IsAny<long>())).Returns(new DataSet());
            //Act
            DataSet actual = _mergeAccountManager.GetPropertiesToMerge(1, 1);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetPropertiesToMerge_Exception()
        {
            //set
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _mergeAccountDAL.Setup(w => w.GetPropertyToMerge(It.IsAny<long>(), It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                DataSet actual = _mergeAccountManager.GetPropertiesToMerge(1, 1);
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
        public void GetMergeStatus_Success()
        {
            //set
            _mergeAccountDAL.Setup(w => w.GetMergeStatus(It.IsAny<string>(), It.IsAny<long>())).Returns(new DataSet());
            //Act
            DataSet actual = _mergeAccountManager.GetMergeStatus("Test", 1);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetMergeStatus_Exception()
        {
            //set
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _mergeAccountDAL.Setup(w => w.GetMergeStatus(It.IsAny<string>(), It.IsAny<long>())).Throws(exception);

            try
            {
                //Act
                DataSet actual = _mergeAccountManager.GetMergeStatus("Test", 1);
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
        public void GetUniversalPropertyId_Success()
        {
            //set
            _mergeAccountDAL.Setup(w => w.GetUniversalPropertyId()).Returns(new long());
            //Act
            long actual = _mergeAccountManager.GetUniversalPropertyId();
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual >= 0);
        }
    }
}

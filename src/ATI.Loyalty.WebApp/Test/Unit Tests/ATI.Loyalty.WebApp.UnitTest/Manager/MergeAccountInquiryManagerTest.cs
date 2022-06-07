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
    public class MergeAccountInquiryManagerTest
    {
        #region Private Variables
        private MergeAccountInquiryManager _mergeAccountInquiryManager = null;
        private Mock<IMergeAccountInquiryDAL> _mergeAccountInquiryDAL = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mergeAccountInquiryDAL = new Mock<IMergeAccountInquiryDAL>();
            _mergeAccountInquiryManager = new MergeAccountInquiryManager(_mergeAccountInquiryDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _mergeAccountInquiryDAL = null;
            _mergeAccountInquiryManager = null;
        }
        #endregion

        [TestMethod]
        public void GetInquiryStatus_Success()
        {
            //set
            _mergeAccountInquiryDAL.Setup(w => w.GetInquiryStatus(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Returns(new DataSet());
            //Act
            DataSet actual = _mergeAccountInquiryManager.GetInquiryStatus("Test", 1, "Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetInquiryStatus_Exception()
        {
            //set
            SqlException exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _mergeAccountInquiryDAL.Setup(w => w.GetInquiryStatus(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Throws(exception);

            try
            {
                //Act
                DataSet actual = _mergeAccountInquiryManager.GetInquiryStatus("Test", 1, "Test");
                //Assert
                Assert.IsNotNull(actual);
                Assert.AreEqual(true, actual.Tables.Count >= 0);
            }
            catch(Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        [TestMethod]
        public void IsPlayerMergeVictim_Success()
        {
            //set
            _mergeAccountInquiryDAL.Setup(w => w.IsPlayerMergeVictim(It.IsAny<long>())).Returns(true);
            //Act
            bool actual = _mergeAccountInquiryManager.IsPlayerMergeVictim(1);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }
    }
}

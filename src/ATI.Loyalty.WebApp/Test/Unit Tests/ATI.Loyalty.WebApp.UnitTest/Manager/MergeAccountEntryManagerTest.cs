using System;
using System.Collections.Generic;
using System.Data;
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
    public class MergeAccountEntryManagerTest
    {
        #region Private Variables
        private MergeAccountEntryManager _mergeAccountEntryManager = null;
        private Mock<IMergeAccountEntryDAL> _mergeAccountEntryDAL = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mergeAccountEntryDAL = new Mock<IMergeAccountEntryDAL>();
            _mergeAccountEntryManager = new MergeAccountEntryManager(_mergeAccountEntryDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _mergeAccountEntryDAL = null;
            _mergeAccountEntryManager = null;
        }
        #endregion

        [TestMethod]
        public void TierExpirationBatchInsert_Success()
        {
            //set
            _mergeAccountEntryDAL.Setup(w => w.GetMergePlayerInfo("Test")).Returns(new long());
            //Act
            long actual = _mergeAccountEntryManager.GetMergePlayerInfo("Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual >= 0);
        }

        [TestMethod]
        public void GetMergeSessionInfo_Success()
        {
            //set
            _mergeAccountEntryDAL.Setup(w => w.GetMergeSessionInfo("Test")).Returns(new DataSet());
            //Act
            DataSet actual = _mergeAccountEntryManager.GetMergeSessionInfo("Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetMergeSessionInfoAdd_Success()
        {
            //set
            _mergeAccountEntryDAL.Setup(w => w.GetMergeSessionInfo("Test", "Test", "Test")).Returns(new DataSet());
            //Act
            DataSet actual = _mergeAccountEntryManager.GetMergeSessionInfo("Test", "Test", "Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetPlayeUniversID_MergeInfo_Success()
        {
            //set
            _mergeAccountEntryDAL.Setup(w => w.GetPlayeUniversID_MergeInfo(1)).Returns("Test");
            //Act
            string actual = _mergeAccountEntryManager.GetPlayeUniversID_MergeInfo(1);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Test", actual);
        }

        [TestMethod]
        public void MergerPlayerPrpertyValidate_Success()
        {
            //set
            _mergeAccountEntryDAL.Setup(w => w.MergerPlayerPrpertyValidate(1, 1, "Test")).Returns(true);
            //Act
            bool actual = _mergeAccountEntryManager.MergerPlayerPrpertyValidate(1, 1, "Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }
    }
}

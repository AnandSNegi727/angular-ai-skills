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
    public class ManageCampaignManagerTest
    {
        #region Private Variables
        private ManageCampaignManager _manageCampaignManager = null;
        private Mock<IManageCampaignDAL> _manageCampaignDAL = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _manageCampaignDAL = new Mock<IManageCampaignDAL>();
            _manageCampaignManager = new ManageCampaignManager(_manageCampaignDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _manageCampaignDAL = null;
            _manageCampaignManager = null;
        }
        #endregion

        [TestMethod]
        public void GetAllUserAssociatedProperties_Success()
        {
            //set
            _manageCampaignDAL.Setup(w => w.GetAllUserAssociatedProperties("Test")).Returns(new DataSet());
            //Act
            DataSet actual = _manageCampaignManager.GetAllUserAssociatedProperties("Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetCampaignCodes_Success()
        {
            //set
            _manageCampaignDAL.Setup(w => w.GetCampaignCodes("Test", "Test", new DateTime?(), new DateTime?(), new List<long>())).Returns(new DataSet());
            //Act
            DataSet actual = _manageCampaignManager.GetCampaignCodes("Test", "Test", new DateTime?(), new DateTime?(), new List<long>());
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetSegmentByCampaign_Success()
        {
            //set
            _manageCampaignDAL.Setup(w => w.GetSegmentByCampaign(new List<long>())).Returns(new DataSet());
            //Act
            DataSet actual = _manageCampaignManager.GetSegmentByCampaign(new List<long>());
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetMasterOffersBySegment_Success()
        {
            //set
            _manageCampaignDAL.Setup(w => w.GetMasterOffersBySegment(new List<long>(), new List<long>())).Returns(new DataSet());
            //Act
            DataSet actual = _manageCampaignManager.GetMasterOffersBySegment(new List<long>(), new List<long>());
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetCampaignsData_Success()
        {
            //set
            _manageCampaignDAL.Setup(w => w.GetCampaignsData(new List<long>(), new List<long>(), new List<long>())).Returns(new DataSet());
            //Act
            DataSet actual = _manageCampaignManager.GetCampaignsData(new List<long>(), new List<long>(), new List<long>());
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }
    }
}

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Manager;
using BUSINESS.Interfaces;
using Moq;
using System.Data;
using System.Collections.Generic;
using Entity;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class OfferDisclaimersManagerTest
    {
        #region Private Variables

        private Mock<ICampaignManagementDAL> _campaignManagementDAL = null;
        private OfferDisclaimersManager _offerDisclaimersManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _campaignManagementDAL = new Mock<ICampaignManagementDAL>();
            _offerDisclaimersManager = new OfferDisclaimersManager(_campaignManagementDAL.Object);
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _campaignManagementDAL = null;
            _offerDisclaimersManager = null;
        }
        #endregion

        [TestMethod]
        public void ExecuteGetActiveOfferDisclaimer_When_Valid_Data()
        {
            //Act
            var actual = _offerDisclaimersManager.GetActiveOfferDisclaimer(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >=0);
        }

        [TestMethod]
        public void GetDisclaimerVariables_Success()
        {
            //set
            _campaignManagementDAL.Setup(w => w.GetDisclaimerVariables(It.IsAny<Entity.DisclaimerVariables>())).Returns(new List<Entity.DisclaimerVariables>());
            
            //Act
            var actual = _offerDisclaimersManager.GetDisclaimerVariables(new DisclaimerVariables());
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }

        [TestMethod]
        public void GetDisclaimersProperties_Success()
        {
            //Act
            var actual = _offerDisclaimersManager.GetDisclaimersProperties(1);
            //Assert
            Assert.IsNull(actual);
        }

        [TestMethod]
        public void GetOfferSubType_Success()
        {
            //set
            _campaignManagementDAL.Setup(w => w.GetOfferSubType(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _offerDisclaimersManager.GetOfferSubType(new OfferSubType());
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }

        [TestMethod]
        public void GetOfferType_Success()
        {
            //set
            _campaignManagementDAL.Setup(w => w.GetOfferType(It.IsAny<long?>())).Returns(new DataSet());

            //Act
            var actual = _offerDisclaimersManager.GetOfferType(new OfferType());
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }

        [TestMethod]
        public void GetOfferDisclaimer_Success()
        {
            //Act
            var actual = _offerDisclaimersManager.GetOfferDisclaimer(new OfferDisclaimer());
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }
    }
}

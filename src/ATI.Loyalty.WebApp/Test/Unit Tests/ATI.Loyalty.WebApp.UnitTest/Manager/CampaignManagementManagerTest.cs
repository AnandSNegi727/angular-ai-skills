using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using BUSINESS.Manager;
using System.Collections.Generic;
using Entity;
using ATI.Loyalty.WebApp.Entity;

namespace UnitTests.Manager
{
    [TestClass]
    public class CampaignManagementManagerTest
    {
        #region Private Variables

        private Mock<ICampaignManagementDAL> _campaignManagementDAL = null;
        private CampaignManagementManager _campaignManagementManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _campaignManagementDAL = new Mock<ICampaignManagementDAL>();
            _campaignManagementManager = new CampaignManagementManager(_campaignManagementDAL.Object);
        }

        #endregion

        #region Test Methods

        #region Manage Campaign

        /// <summary>
        /// Executes the get all user associated properties by username and propertyids when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getAllUserAssociatedProperties_When_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetAllUserAssociatedProperties(It.IsAny<string>(), It.IsAny<string>())).Returns(new DataSet());

            //Act
            var actual = _campaignManagementManager.GetAllUserAssociatedProperties("test", "T");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes when get all user associated properties by username and propertyids throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_getAllUserAssociatedProperties_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetAllUserAssociatedProperties(It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetAllUserAssociatedProperties("test", "T");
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
        /// Executes the get prop and prop group by property identifier list when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getPropAndPropGroupByPropIdList_When_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPropAndPropGroup(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<OfferProperty>());

            //Act
            var actual = _campaignManagementManager.GetPropAndPropGroup("T");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Executes when get prop and prop group by property identifier list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_getPropAndPropGroupByPropIdList_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPropAndPropGroup(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            List<OfferProperty> lst = null;
            try
            {
                lst = _campaignManagementManager.GetPropAndPropGroup("T");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        
        /// <summary>
        /// Executes the get campaign details with campaignId when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getCampaignDetails_With_CampaignId_When_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignDetails(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _campaignManagementManager.GetCampaignDetails(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the when get campaign details with campaignId throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_getCampaignDetails_With_CampaignId_Throws_Exception()
        {

            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignDetails(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetCampaignDetails(1);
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
        /// Executes the validate get barcode details by barcode list when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_validateGetBarcodeDetailsByBarcodeList_When_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.ValidateGetBarcodeDetails(It.IsAny<string>())).Returns(new DataSet());

            //Act
            var actual = _campaignManagementManager.ValidateGetBarcodeDetails("1234");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes when validate get barcode details by barcode list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_validateGetBarcodeDetailsByBarcodeList_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.ValidateGetBarcodeDetails(It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.ValidateGetBarcodeDetails("1234");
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
        /// Executes the get campaign offers with campaignId when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_getCampaignOffers_With_CampaignId_When_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignOffers(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _campaignManagementManager.GetCampaignOffers(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes the when get campaign offers with campaignId throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_getCampaignOffers_With_CampaignId_Throws_Exception()
        {

            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignOffers(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetCampaignOffers(1);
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
        /// Executes when get campaign offers by CampaignId and PlayerId when returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetCampaignOffersByCampaignAndPlayerID_When_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignOffersByCampaignAndPlayerID(It.IsAny<long>(), It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _campaignManagementManager.GetCampaignOffersByCampaignAndPlayerID(1,1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes when get campaign offers by CampaignId and PlayerId throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetCampaignOffersByCampaignAndPlayerID_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignOffersByCampaignAndPlayerID(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetCampaignOffersByCampaignAndPlayerID(1,1);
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
        /// Executes when get campaigns filter search returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetCampaignsFilterSearch_When_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignsData(It.IsAny<Campaign>())).Returns(new List<Campaign>());

            //Act
            var actual = _campaignManagementManager.GetCampaignsFilterSearch(new Campaign { });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Executes when get campaigns filter search throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetCampaignsFilterSearch_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignsData(It.IsAny<Campaign>())).Throws(new Exception("SQL Exception"));

            //Act
            List<Campaign> lst = null;
            try
            {
                lst = _campaignManagementManager.GetCampaignsFilterSearch(new Campaign { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when get offer master max enddate min start date by campaignid returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetOfferMasterMaxEndDateMinStartDateByCampaignID_When_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferMasterMaxEndDateMinStartDateByCampaignID(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _campaignManagementManager.GetOfferMasterMaxEndDateMinStartDateByCampaignID(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes when get offer master max enddate min start date by campaignid throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferMasterMaxEndDateMinStartDateByCampaignID_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferMasterMaxEndDateMinStartDateByCampaignID(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetOfferMasterMaxEndDateMinStartDateByCampaignID(1);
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
        /// Executes when get all campaign list returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllCampaignList_When_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetAllCampaignList()).Returns(new List<Campaign>());

            //Act
            var actual = _campaignManagementManager.GetAllCampaignList();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Executes when get all campaign list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetAllCampaignList_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetAllCampaignList()).Throws(new Exception("SQL Exception"));

            //Act
            List<Campaign> lst = null;
            try
            {
                lst = _campaignManagementManager.GetAllCampaignList();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when insert campaign returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_InsertCampaign_When_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertCampaign(It.IsAny<Campaign>())).Returns(1);

            //Act
            long result = -1;
            result = _campaignManagementManager.InsertCampaign(new Campaign { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when insert campaign throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertCampaign_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertCampaign(It.IsAny<Campaign>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.InsertCampaign(new Campaign { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when update campaign returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateCampaign_When_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateCampaign(It.IsAny<Campaign>())).Returns(1);

            //Act
            long result = -1;
            result = _campaignManagementManager.UpdateCampaign(new Campaign { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when update campaign throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateCampaign_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateCampaign(It.IsAny<Campaign>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.UpdateCampaign(new Campaign { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        
        /// <summary>
        /// Executes when void by offer campaign id returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_VoidByOfferCampaignId_When_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.VoidByOfferCampaignId(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>())).Returns(1);

            //Act
            long result = -1;
            result = _campaignManagementManager.VoidByOfferCampaignId(1,1,"oladmin",1, "oladmin", "oladmin");

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when void by offer campaign id throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_VoidByOfferCampaignId_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.VoidByOfferCampaignId(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.VoidByOfferCampaignId(1, 1, "oladmin", 1, "oladmin", "oladmin");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Void By Offer All Player CampaignId returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_VoidByOfferAllPlayerCampaignId_When_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.VoidByOfferAllPlayerCampaignId(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>())).Returns(1);

            //Act
            long result = -1;
            result = _campaignManagementManager.VoidByOfferAllPlayerCampaignId(1, "oladmin", 1, "oladmin", "oladmin");

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when Void By Offer All Player CampaignId throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_VoidByOfferAllPlayerCampaignId_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.VoidByOfferAllPlayerCampaignId(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.VoidByOfferAllPlayerCampaignId(1, "oladmin", 1, "oladmin", "oladmin");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        #endregion

        #region Manage Segment

        /// <summary>
        /// Executes when Get Segment By Campaign returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetSegmentByCampaign_When_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSegmentByCampaign(It.IsAny<Segment>())).Returns(new List<Segment>());

            //Act
            var result = _campaignManagementManager.GetSegmentByCampaign(new Segment { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get Segment By Campaign throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetSegmentByCampaign_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSegmentByCampaign(It.IsAny<Segment>())).Throws(new Exception { });

            //Act
            List<Segment> lst = null;
            try
            {
                lst = _campaignManagementManager.GetSegmentByCampaign(new Segment { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Get Segments By CampaignId All returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetSegmentsByCampaignIdAll_When_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSegmentsByCampaignIdAll(It.IsAny<long>())).Returns(new List<Segment>());

            //Act
            var result = _campaignManagementManager.GetSegmentsByCampaignIdAll(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get Segments By CampaignId All throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetSegmentsByCampaignIdAll_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSegmentsByCampaignIdAll(It.IsAny<long>())).Throws(new Exception { });

            //Act
            List<Segment> lst = null;
            try
            {
                lst = _campaignManagementManager.GetSegmentsByCampaignIdAll(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        
        /// <summary>
        /// Executes when Get Segment By SegmentID returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetSegmentBySegmentID_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSegmentBySegmentID(It.IsAny<Segment>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetSegmentBySegmentID(new Segment { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Segment By SegmentID throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetSegmentBySegmentID_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSegmentBySegmentID(It.IsAny<Segment>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetSegmentBySegmentID(new Segment { });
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
        /// Executes Get Segment By Segment when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetSegmentBySegment_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSegmentBySegment(It.IsAny<List<long>>(), It.IsAny<long>(), It.IsAny<string>())).Returns(new DataSet());

            //Act
            var lst = new List<long>();
            lst.Add(1);
            var actual = _campaignManagementManager.GetSegmentBySegment(lst, 1,"true");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Segment By Segment throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetSegmentBySegment_Throws_Exception()
        {

            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSegmentBySegment(It.IsAny<List<long>>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null; var lst = new List<long>();
            lst.Add(1);
            try
            {
                ds = _campaignManagementManager.GetSegmentBySegment(lst,1,"true");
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
        /// Executes when Clear Players From Segment returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_ClearPlayersFromSegment_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.ClearPlayersFromSegment(It.IsAny<long>(), It.IsAny<string>())).Returns(1);

            //Act
            var result = _campaignManagementManager.ClearPlayersFromSegment(new Segment { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when Clear Players From Segment throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_ClearPlayersFromSegment_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.ClearPlayersFromSegment(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.ClearPlayersFromSegment(new Segment { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Insert Segment returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertSegment_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertSegment(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(1);

            //Act
            long result = -1;
            result = _campaignManagementManager.InsertSegment(new Segment { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when Insert Segment throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertSegment_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertSegment(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.InsertSegment(new Segment { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Update Segment returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateSegment_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateSegment(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(1);

            //Act
            var result = _campaignManagementManager.UpdateSegment(new Segment { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when Update Segment throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateSegment_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateSegment(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.UpdateSegment(new Segment { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        #endregion

        #region Manage Players

        /// <summary>
        /// Executes when Get Players By Segment returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayersBySegment_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPlyersBySegment(It.IsAny<PlyersOffer>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetPlyersBySegment(new PlyersOffer { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Players By Segment throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayersBySegment_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPlyersBySegment(It.IsAny<PlyersOffer>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetPlyersBySegment(new PlyersOffer { });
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
        /// Executes when Get Player Offer By SegmentID returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerOfferBySegmentID_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPlayerOfferBySegmentID(It.IsAny<PlyersOffer>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetPlayerOfferBySegmentID(new PlyersOffer { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Player Offer By SegmentID throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerOfferBySegmentID_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPlayerOfferBySegmentID(It.IsAny<PlyersOffer>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetPlayerOfferBySegmentID(new PlyersOffer { });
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
        /// Executes when Get Player Offer By CampaignID returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerOfferByCampaignID_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPlayerOfferByCampaignID(It.IsAny<PlyersOffer>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetPlayerOfferByCampaignID(new PlyersOffer { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Player Offer By CampaignID throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerOfferByCampaignID_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPlayerOfferByCampaignID(It.IsAny<PlyersOffer>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetPlayerOfferByCampaignID(new PlyersOffer { });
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
        /// Executes when Get Player Offer By ID returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerOfferByID_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPlayerOfferByID(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetPlayerOfferByID(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Player Offer By ID throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerOfferByID_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPlayerOfferByID(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetPlayerOfferByID(1);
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
        /// Executes when Update Offer Player Detail returns valid data. 
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateOfferPlayerDetail_Returns_ValidData() 
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateOfferPlayerDetail(It.IsAny<PlyersOffer>())).Returns(1);

            //Act
            var result = _campaignManagementManager.UpdateOfferPlayerDetail(new PlyersOffer { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when Update Offer Player Detail throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateOfferPlayerDetail_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateOfferPlayerDetail(It.IsAny<PlyersOffer>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.UpdateOfferPlayerDetail(new PlyersOffer { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Executes when Get PlayerInfo returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerInfo_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.getPlayerInfo(It.IsAny<string>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.getPlayerInfo("test");

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Player Info throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerInfo_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.getPlayerInfo(It.IsAny<string>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.getPlayerInfo("test");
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
        /// Executes when Assign Offer To Player returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_AssignOfferToPlayer_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.AssignOfferToPlayer(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(1);

            //Act
            long result = -1;
            result = _campaignManagementManager.AssignOfferToPlayer(1, 1,1,1,1,null,null, "oladmin",null);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when Assign Offer To Player throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_AssignOfferToPlayer_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.AssignOfferToPlayer(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.AssignOfferToPlayer(1, 1, 1, 1, 1, null, null, "oladmin", null);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Is Barcode Exists returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsBarcodeExists_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.IsBarcodeExists(It.IsAny<string>(), It.IsAny<long>())).Returns(false);

            //Act
            bool result = false;
            result = _campaignManagementManager.IsBarcodeExists("BAR1",1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes when Is Barcode Exists throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_IsBarcodeExists_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.IsBarcodeExists(It.IsAny<string>(), It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            bool result = false;
            try
            {
                result = _campaignManagementManager.IsBarcodeExists("BAR1", 1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        #endregion

        #region Manage Master Offers
        /// <summary>
        /// Executes when Get Master Offers By Segment returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMasterOffersBySegment_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetMasterOffersBySegment(It.IsAny<OfferDetails>())).Returns(new List<OfferDetails>());

            //Act
            var result = _campaignManagementManager.GetMasterOffersBySegment(new OfferDetails { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get Master Offers By Segment throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMasterOffersBySegment_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetMasterOffersBySegment(It.IsAny<OfferDetails>())).Throws(new Exception { });

            //Act
            List<OfferDetails> lst = null;
            try
            {
                lst = _campaignManagementManager.GetMasterOffersBySegment(new OfferDetails { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Get Master Offers By Campaign returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMasterOffersByCampaign_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetMasterOffersByCampaign(It.IsAny<OfferDetails>())).Returns(new List<OfferDetails>());

            //Act
            var result = _campaignManagementManager.GetMasterOffersByCampaign(new OfferDetails { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get Master Offers By Campaign throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMasterOffersByCampaign_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetMasterOffersByCampaign(It.IsAny<OfferDetails>())).Throws(new Exception { });

            //Act
            List<OfferDetails> lst = null;
            try
            {
                lst = _campaignManagementManager.GetMasterOffersByCampaign(new OfferDetails { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        
        /// <summary>
        /// Executes when Get Master Offers By Campaign DataSet returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMasterOffersByCampaignDataSet_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetMasterOffersByCampaignDataSet(It.IsAny<OfferDetails>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetMasterOffersByCampaignDataSet(new OfferDetails { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Master Offers By Campaign DataSet throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMasterOffersByCampaignDataSet_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetMasterOffersByCampaignDataSet(It.IsAny<OfferDetails>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetMasterOffersByCampaignDataSet(new OfferDetails { });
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
        /// Executes when  Get Master Offers List By SegmentID  returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMasterOffersListBySegmentID_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetMasterOffersListBySegmentID(It.IsAny<long>())).Returns(new List<OfferDetails>());

            //Act
            var result = _campaignManagementManager.GetMasterOffersListBySegmentID(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get Master Offers List By SegmentID throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMasterOffersListBySegmentID_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetMasterOffersListBySegmentID(It.IsAny<long>())).Throws(new Exception { });

            //Act
            List<OfferDetails> lst = null;
            try
            {
                lst = _campaignManagementManager.GetMasterOffersListBySegmentID(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Get Offer Type returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferType_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferType(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetOfferType(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Offer Type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferType_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferType(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetOfferType(1);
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
        /// Executes when Get Offer Detail by OfferId  returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferDetailbyOfferId_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferDetailbyOfferId(It.IsAny<OfferDetails>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetOfferDetailbyOfferId(new OfferDetails { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Offer Detail by OfferId throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferDetailbyOfferId_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferDetailbyOfferId(It.IsAny<OfferDetails>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetOfferDetailbyOfferId(new OfferDetails { });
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
        /// Executes when Get Offer Detail by OfferId With OfferId throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferDetailbyOfferIdWithOfferId_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferDetailsByID(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetOfferDetailbyOfferId(0);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Offer Detail by OfferId With OfferId throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferDetailbyOfferIdWithOfferId_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferDetailsByID(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetOfferDetailbyOfferId(1);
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
        /// Executes when Insert Master Offer Details returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertMasterOfferDetails_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertMasterOfferDetails(It.IsAny<OfferDetails>())).Returns(It.IsAny<long>());

            //Act
            long result = -1;
            result = _campaignManagementManager.InsertMasterOfferDetails(new OfferDetails { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }

        /// <summary>
        /// Executes when Insert Master Offer Details throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertMasterOfferDetails_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertMasterOfferDetails(It.IsAny<OfferDetails>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.InsertMasterOfferDetails(new OfferDetails { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Update Master Offer Details returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateMasterOfferDetails_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateMasterOfferDetails(It.IsAny<OfferDetails>())).Returns(It.IsAny<long>());

            //Act
            long result = -1;
            result = _campaignManagementManager.UpdateMasterOfferDetails(new OfferDetails { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }

        /// <summary>
        /// Executes when Update Master Offer Details throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateMasterOfferDetails_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateMasterOfferDetails(It.IsAny<OfferDetails>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.UpdateMasterOfferDetails(new OfferDetails { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        
        /// <summary>
        /// Executes when Update Master Offer Details Campaign returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateMasterOfferDetailsCampaign_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateMasterOfferDetailsCampaign(It.IsAny<OfferDetails>())).Returns(It.IsAny<long>());

            //Act
            long result = -1;
            result = _campaignManagementManager.UpdateMasterOfferDetailsCampaign(new OfferDetails { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }

        /// <summary>
        /// Executes when Update Master Offer Details Campaign throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateMasterOfferDetailsCampaign_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateMasterOfferDetailsCampaign(It.IsAny<OfferDetails>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.UpdateMasterOfferDetailsCampaign(new OfferDetails { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        #endregion

        #region Manage Master Offer Blackouts

        /// <summary>
        /// Executes when Get Master Offers BlackOut Dates returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMasterOffersBlackOutDates_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferBlackouts(It.IsAny<OfferDetails>())).Returns(new DataSet());

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetMasterOffersBlackOutDates(new OfferDetails { });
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
        /// Executes when Get Master Offers BlackOut Dates throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMasterOffersBlackOutDates_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferBlackouts(It.IsAny<OfferDetails>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetMasterOffersBlackOutDates(new OfferDetails { });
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
        /// Executes when Get Offer Blackouts By ID returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferBlackoutsByID_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferBlackoutsByID(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetOfferBlackoutsByID(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Offer Blackouts By ID throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferBlackoutsByID_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferBlackoutsByID(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetOfferBlackoutsByID(1);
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
        /// Executes when Insert Offer Master BlackOut Date returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertOfferMasterBlackOutDate_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertOfferMasterBlackOutDate(It.IsAny<OfferDetails>())).Returns(It.IsAny<long>());

            //Act
            long result = -1;
            result = _campaignManagementManager.InsertOfferMasterBlackOutDate(new OfferDetails { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }

        /// <summary>
        /// Executes when Insert Offer Master BlackOut Date throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertOfferMasterBlackOutDate_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertOfferMasterBlackOutDate(It.IsAny<OfferDetails>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.InsertOfferMasterBlackOutDate(new OfferDetails { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Update Offer Master BlackOut Date returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateOfferMasterBlackOutDate_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateOfferMasterBlackOutDate(It.IsAny<OfferDetails>())).Returns(It.IsAny<long>());

            //Act
            long result = -1;
            result = _campaignManagementManager.UpdateOfferMasterBlackOutDate(new OfferDetails { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }

        /// <summary>
        /// Executes when Update Offer Master BlackOut Date throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateOfferMasterBlackOutDate_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateOfferMasterBlackOutDate(It.IsAny<OfferDetails>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.UpdateOfferMasterBlackOutDate(new OfferDetails { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        #endregion

        #region Package/Program
        /// <summary>
        /// Executes when Get BCOPackage returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBCOPackage_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetBCOPackage(It.IsAny<long>(), It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetBCOPackage(1, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get BCOPackage throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBCOPackage_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetBCOPackage(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetBCOPackage(1, 1);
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
        /// Executes when Insert Update BCOPackage returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertUpdateBCOPackage_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertUpdateBCOPackage(It.IsAny<List<CampaignBCOPackage>>(), It.IsAny<string>())).Returns(false);

            //Act
            bool result = false;
            var lstCampaign = new List<CampaignBCOPackage>();
            lstCampaign.Add(new CampaignBCOPackage());
            result = _campaignManagementManager.InsertUpdateBCOPackage(lstCampaign, "User");

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes when Insert Update BCOPackage throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertUpdateBCOPackage_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertUpdateBCOPackage(It.IsAny<List<CampaignBCOPackage>>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            bool result = false;
            try
            {
                var lstCampaign = new List<CampaignBCOPackage>();
                lstCampaign.Add(new CampaignBCOPackage());
                result = _campaignManagementManager.InsertUpdateBCOPackage(lstCampaign, "User");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Update Master Offer Start End Date returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateMasterOfferStartEndDate_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateMasterOfferStartEndDate(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>())).Returns(1);

            //Act
            long result = -1;
            result = _campaignManagementManager.UpdateMasterOfferStartEndDate(1, DateTime.Now, DateTime.Now, "oladmin");

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when  Update Master Offer Start End Date throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateMasterOfferStartEndDate_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateMasterOfferStartEndDate(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.UpdateMasterOfferStartEndDate(1, DateTime.Now, DateTime.Now, "oladmin");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Get BCO ProgramType returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBCOProgramType_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetBCOProgramType(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetBCOProgramType(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get BCO ProgramType throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBCOProgramType_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetBCOProgramType(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetBCOProgramType(1);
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
        /// Executes when Get BCO Program returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBCOProgram_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetBCOProgram(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetBCOProgram(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get BCO Program throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBCOProgram_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetBCOProgram(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetBCOProgram(1);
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
        /// Executes when Get BCO Booking Type returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBCOBookingType_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetBCOBookingType(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetBCOBookingType(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get BCO Booking Type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetBCOBookingType_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetBCOBookingType(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetBCOBookingType(1);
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
        /// Executes when Get Campaign Status returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetCampaignStatus_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignStatus(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetCampaignStatus(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Campaign Status throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetCampaignStatus_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignStatus(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetCampaignStatus(1);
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
        /// Executes when Get Remainder Type returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetRemainderType_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetRemainderType(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetRemainderType(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Remainder Type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetRemainderType_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetRemainderType(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetRemainderType(1);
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
        /// Executes when Get Distribution Channel List returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetDistributionChannelList_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetDistributionChannelList()).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetDistributionChannelList();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Distribution Channel List throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetDistributionChannelList_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetDistributionChannelList()).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetDistributionChannelList();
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
        /// Executes when Get Offer Sub Type returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferSubType_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferSubType(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetOfferSubType(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Offer Sub Type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferSubType_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferSubType(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetOfferSubType(1);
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
        /// Executes when Get Disclaimer returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetDisclaimer_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetDisclaimer(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetDisclaimer(1, 1, null, null);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Disclaimer throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetDisclaimer_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetDisclaimer(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetDisclaimer(1, 1, null, null);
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
        /// Executes when Get Offer Sub Type Panel returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferSubTypePanel_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferSubTypePanel(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetOfferSubTypePanel(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Offer Sub Type Panel throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetOfferSubTypePanel_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetOfferSubTypePanel(It.IsAny<long>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetOfferSubTypePanel(1);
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

        #region  CampaignDocumentType

        /// <summary>
        /// Executes when Get Campaign Document Type returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetCampaignDocumentType_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignDocumentType(It.IsAny<CampaignDocumentType>())).Returns(new List<CampaignDocumentType>());

            //Act
            var result = _campaignManagementManager.GetCampaignDocumentType(new CampaignDocumentType { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get Campaign Document Type throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetCampaignDocumentType_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignDocumentType(It.IsAny<CampaignDocumentType>())).Throws(new Exception { });

            //Act
            List<CampaignDocumentType> lst = null;
            try
            {
                lst = _campaignManagementManager.GetCampaignDocumentType(new CampaignDocumentType { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        #endregion

        #region  CampaignDocuments

        /// <summary>
        /// Executes when Insert Campaign Documents returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertCampaignDocuments_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertCampaignDocuments(It.IsAny<CampaignDocuments>())).Returns(It.IsAny<long>());

            //Act
            long result = -1;
            result = _campaignManagementManager.InsertCampaignDocuments(new CampaignDocuments { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }

        /// <summary>
        /// Executes when Insert Campaign Documents throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertCampaignDocuments_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.InsertCampaignDocuments(It.IsAny<CampaignDocuments>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.InsertCampaignDocuments(new CampaignDocuments { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Update Campaign Documents returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateCampaignDocuments_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateCampaignDocuments(It.IsAny<CampaignDocuments>())).Returns(It.IsAny<long>());

            //Act
            long result = -1;
            result = _campaignManagementManager.UpdateCampaignDocuments(new CampaignDocuments { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }

        /// <summary>
        /// Executes when Update Campaign Documents throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_UpdateCampaignDocuments_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.UpdateCampaignDocuments(It.IsAny<CampaignDocuments>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.UpdateCampaignDocuments(new CampaignDocuments { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Get Campaign Documents returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetCampaignDocuments_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignDocuments(It.IsAny<CampaignDocuments>())).Returns(new List<CampaignDocuments>());

            //Act
            var result = _campaignManagementManager.GetCampaignDocuments(new CampaignDocuments { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get Campaign Documents throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetCampaignDocuments_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignDocuments(It.IsAny<CampaignDocuments>())).Throws(new Exception { });

            //Act
            List<CampaignDocuments> lst = null;
            try
            {
                lst = _campaignManagementManager.GetCampaignDocuments(new CampaignDocuments { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Get Sub Type Element returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetSubTypeElement_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSubTypeElement(It.IsAny<PanelTypeEnum>(), It.IsAny<string>())).Returns(new List<SubTypeElement>());

            //Act
            var result = _campaignManagementManager.GetSubTypeElement(new PanelTypeEnum { }, null);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get Sub Type Element throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetSubTypeElement_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSubTypeElement(It.IsAny<PanelTypeEnum>(), It.IsAny<string>())).Throws(new Exception { });

            //Act
            List<SubTypeElement> lst = null;
            try
            {
                lst = _campaignManagementManager.GetSubTypeElement(new PanelTypeEnum { }, null);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        
        /// <summary>
        /// Executes when Deploy Campaign returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_DeployCampaign_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.DeployCampaign(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(1);

            //Act
            long result = -1;
            result = _campaignManagementManager.DeployCampaign(1, "oladmin", "", 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when Deploy Campaign throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_DeployCampaign_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.DeployCampaign(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.DeployCampaign(1, "oladmin", "", 1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        #endregion

        #region Email Notification
        /// <summary>
        /// Executes when Campaign Notification Email Insert Update returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_CampaignNotificationEmail_InsUpd_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.CampaignNotificationEmail_InsUpd(It.IsAny<CampaignEmailsNotification>())).Returns(It.IsAny<long>());

            //Act
            long result = -1;
            result = _campaignManagementManager.CampaignNotificationEmail_InsUpd(new CampaignEmailsNotification { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }

        /// <summary>
        /// Executes when Campaign Notification Email Insert Update throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_CampaignNotificationEmail_InsUpd_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.CampaignNotificationEmail_InsUpd(It.IsAny<CampaignEmailsNotification>())).Throws(new Exception { });

            //Act
            long result = -1;
            try
            {
                result = _campaignManagementManager.CampaignNotificationEmail_InsUpd(new CampaignEmailsNotification { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Get Campaign Email Notification Data returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetCampaignEmailNotificationData_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignEmailNotificationData(It.IsAny<CampaignEmailsNotification>())).Returns(new List<CampaignEmailsNotification>());

            //Act
            var result = _campaignManagementManager.GetCampaignEmailNotificationData(new CampaignEmailsNotification { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get Campaign Email Notification Data throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetCampaignEmailNotificationData_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetCampaignEmailNotificationData(It.IsAny<CampaignEmailsNotification>())).Throws(new Exception { });

            //Act
            List<CampaignEmailsNotification> lst = null;
            try
            {
                lst = _campaignManagementManager.GetCampaignEmailNotificationData(new CampaignEmailsNotification { });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes when Get Pre Post Message Data returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPrePostMessageData_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPrePostMessageData(It.IsAny<CampaignEmailsNotification>())).Returns(new DataSet());

            //Act
            var result = _campaignManagementManager.GetPrePostMessageData(new CampaignEmailsNotification { });

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Pre Post Message Data throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPrePostMessageData_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetPrePostMessageData(It.IsAny<CampaignEmailsNotification>())).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _campaignManagementManager.GetPrePostMessageData(new CampaignEmailsNotification { });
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

        /// <summary>
        /// Executes when Get Segment Comparisons returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetSegmentComparisons_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSegmentComparisons(It.IsAny<long>(), It.IsAny<long>())).Returns(new List<SegmentCompare>());
            
            //Act
            var result = _campaignManagementManager.GetSegmentComparisons(0, 0);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get Segment Comparisons throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetSegmentComparisons_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetSegmentComparisons(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            //Act
            List<SegmentCompare> lst = null;
            try
            {
                lst = _campaignManagementManager.GetSegmentComparisons(0, 0);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        
        /// <summary>
        /// Executes when Get All Active Campaigns returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetAllActiveCampaigns_Returns_ValidData()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetAllActiveCampaigns()).Returns(new List<Campaign>());

            //Act
            var result = _campaignManagementManager.GetAllActiveCampaigns();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Executes when Get All Active Campaigns throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetAllActiveCampaigns_Throws_Exception()
        {
            //Arrange
            _campaignManagementDAL.Setup(x => x.GetAllActiveCampaigns()).Throws(new Exception { });
            //Act
            List<Campaign> lst = null;
            try
            {
                lst = _campaignManagementManager.GetAllActiveCampaigns();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, lst);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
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
            _campaignManagementDAL = null;
            _campaignManagementManager = null;
        }
        #endregion
    }
}

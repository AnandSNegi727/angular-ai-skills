using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Authentication;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.Common.Shared.BusinessObjects.DataStore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.ServiceHost;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using Ati.Buckets.Models.BO.Transactions;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace OasisLoyalty.UniMergeService.UnitTest
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class UnimergeWebServiceTest
    {
        #region Private variables
        /// <summary>
        /// The logger
        /// </summary>
        private Mock<ILogger> _logger = null;
        /// <summary>
        /// The uni merge service dal
        /// </summary>
        private Mock<IUniMergeServiceDAL> _uniMergeServiceDAL = null;
        /// <summary>
        /// The balance dal
        /// </summary>
        private Mock<IBalanceDAL> _balanceDAL = null;
        /// <summary>
        /// The unimerge web service
        /// </summary>
        private UniMergeWebService unimergeWebService = null;

        private Mock<IExclusionManager> _exclusionManager = null;

        private long totalRecords;
        #endregion

        #region Private Constants
        /// <summary>
        /// The SQL exception
        /// </summary>
        private const string SQL_EXCEPTION = "SQL exception";
        private const string SUCCESS = "Success";
        private const string EXCEPTION = "Exception of type 'System.Exception' was thrown.";
        #endregion

        #region Test Initialise
        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _logger = new Mock<ILogger>();
            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);
            _uniMergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_uniMergeServiceDAL.Object);
            _balanceDAL = new Mock<IBalanceDAL>();
            UnityContainer.Unity.CheckRegistered<IBalanceDAL>(_balanceDAL.Object);
            _exclusionManager = new Mock<IExclusionManager>();
            UnityContainer.Unity.CheckRegistered<IExclusionManager>(_exclusionManager.Object);
            unimergeWebService = new UniMergeWebService(_uniMergeServiceDAL.Object, _logger.Object, _balanceDAL.Object, _exclusionManager.Object);
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get bucket display names when display names return valid dataset.
        /// </summary>
        [TestMethod]
        public void Execute_GetBucketDisplayNames_WhenDisplayNames_Return_Valid_Dataset()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetBucketDisplayName()).Returns(new DisplayNames { });

            //Act
            var bucketDisplayNames = unimergeWebService.GetBucketDisplayName();

            //Assert
            Assert.IsNotNull(bucketDisplayNames);
        }

        /// <summary>
        /// Executes the get bucket display names when display names throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetBucketDisplayNames_WhenDisplayNames_Throws_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetBucketDisplayName()).Throws(new Exception(SQL_EXCEPTION));

            //Act
            DisplayNames bucketDisplayNames = unimergeWebService.GetBucketDisplayName();

            //Assert
            Assert.AreEqual(null, bucketDisplayNames);
        }

        /// <summary>
        /// Executes the when merge stop code returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergeStopCode_Returns_true()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeStopCode(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool mergeStopCodes = unimergeWebService.MergeStopCode(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergeStopCodes);
            Assert.AreEqual(true, mergeStopCodes);

        }

        /// <summary>
        /// Executes the when merge stop code throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergeStopCode_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeStopCode(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool mergeStopCodes = unimergeWebService.MergeStopCode(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergeStopCodes);
            Assert.AreEqual(false, mergeStopCodes);
        }

        /// <summary>
        /// Executes the when merge tier points returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergeTierPoints_Returns_true()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), false)).Returns(true);

            //Act
            bool mergeTierPoints = unimergeWebService.MergeTierPoints(0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergeTierPoints);
            Assert.AreEqual(true, mergeTierPoints);
        }

        /// <summary>
        /// Executes the when merge tier points throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergeTierPoints_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), false)).Throws(new Exception());

            //Act
            bool mergeTierPoints = unimergeWebService.MergeTierPoints(0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergeTierPoints);
            Assert.AreEqual(false, mergeTierPoints);
        }

        /// <summary>
        /// Executes the when merge player information returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergePlayerInfo_Returns_true()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergePlayerInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool mergePlayerInfo = unimergeWebService.MergePlayerInfo(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergePlayerInfo);
            Assert.AreEqual(true, mergePlayerInfo);
        }

        /// <summary>
        /// Executes the when merge player information throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergePlayerInfo_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergePlayerInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool mergePlayerInfo = unimergeWebService.MergePlayerInfo(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergePlayerInfo);
            Assert.AreEqual(false, mergePlayerInfo);
        }

        /// <summary>
        /// Executes the when merge player buckets returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergePlayerBuckets_Returns_true()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);

            //Act
            bool mergePlayerBuckets = unimergeWebService.MergePlayerEBBuckets(0, 0, 0, 0, 0, 0, string.Empty, 0);

            //Assert
            Assert.IsNotNull(mergePlayerBuckets);
            Assert.AreEqual(true, mergePlayerBuckets);
        }

        /// <summary>
        /// Executes the when merge player buckets throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergePlayerBuckets_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool mergePlayerBuckets = unimergeWebService.MergePlayerEBBuckets(0, 0, 0, 0, 0, 0, string.Empty, 0);

            //Assert
            Assert.IsNotNull(mergePlayerBuckets);
            Assert.AreEqual(false, mergePlayerBuckets);
        }
        /// <summary>
        /// Executes the when merge play returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergePlay_Returns_true()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergePlay(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool mergePlay = unimergeWebService.MergePlay(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergePlay);
            Assert.AreEqual(true, mergePlay);
        }

        /// <summary>
        /// Executes the when merge play throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergePlay_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergePlay(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool mergePlay = unimergeWebService.MergePlay(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergePlay);
            Assert.AreEqual(false, mergePlay);
        }


        /// <summary>
        /// Executes the when merge achievers returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergeAchievers_Returns_true()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeAchievers(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool mergeAchievers = unimergeWebService.MergeAchievers(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergeAchievers);
            Assert.AreEqual(true, mergeAchievers);
        }

        /// <summary>
        /// Executes the when merge achievers throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergeAchievers_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeAchievers(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool mergeAchievers = unimergeWebService.MergeAchievers(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergeAchievers);
            Assert.AreEqual(false, mergeAchievers);
        }

        /// <summary>
        /// Executes the when merge status returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergeStatus_Returns_true()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeStatus(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool mergeStatus = unimergeWebService.MergeStatus(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergeStatus);
            Assert.AreEqual(true, mergeStatus);
        }

        /// <summary>
        /// Executes the when merge status throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergeStatus_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeStatus(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool mergeStatus = unimergeWebService.MergeStatus(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergeStatus);
            Assert.AreEqual(false, mergeStatus);
        }

        /// <summary>
        /// Executes the when rebuild trips returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_RebuildTrips_Returns_true()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.RebuildTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(true);

            //Act
            bool rebuildTrips = unimergeWebService.RebuildTrips(0, 0, 0, string.Empty);

            //Assert
            Assert.IsNotNull(rebuildTrips);
            Assert.AreEqual(true, rebuildTrips);
        }

        /// <summary>
        /// Executes the when rebuild trips throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_RebuildTrips_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.RebuildTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            bool rebuildTrips = unimergeWebService.RebuildTrips(0, 0, 0, string.Empty);

            //Assert
            Assert.IsNotNull(rebuildTrips);
            Assert.AreEqual(false, rebuildTrips);
        }

        /// <summary>
        /// Executes the when merge player hosts returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergePlayerHosts_Returns_true()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergePlayerHosts(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool mergePlayerHosts = unimergeWebService.MergePlayerHosts(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergePlayerHosts);
            Assert.AreEqual(true, mergePlayerHosts);
        }

        /// <summary>
        /// Executes the when merge player hosts throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergePlayerHosts_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergePlayerHosts(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool mergePlayerHosts = unimergeWebService.MergePlayerHosts(0, 0, 0, 0, 0, 0, 0);

            //Assert
            Assert.IsNotNull(mergePlayerHosts);
            Assert.AreEqual(false, mergePlayerHosts);
        }

        /// <summary>
        /// Executes the when get p layer host counts returns valid number of host count.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPLayerHostCounts_Returns_ValidNumberOfHostCount()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPlayerHostCount(It.IsAny<long>())).Returns(3);

            //Act
            int playerHostCount = unimergeWebService.GetPlayerHostCount(0);

            //Assert
            Assert.IsNotNull(playerHostCount);
            Assert.AreEqual(3, playerHostCount);
        }

        /// <summary>
        /// Executes the when get player host count throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerHostCount_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPlayerHostCount(It.IsAny<long>())).Throws(new Exception());

            //Act
            int getPlayerHostCount = unimergeWebService.GetPlayerHostCount(0);

            //Assert
            Assert.IsNotNull(getPlayerHostCount);
            Assert.AreEqual(-1, getPlayerHostCount);
        }

        /// <summary>
        /// Executes the when get player merge information returns valid result.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerMergeInfo_Returns_ValidResult()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetMergePlayerInfo(It.IsAny<string>())).Returns(2);

            //Act
            long getMergePlayerInfo = unimergeWebService.GetMergePlayerInfo(string.Empty);

            //Assert
            Assert.IsNotNull(getMergePlayerInfo);
            Assert.AreEqual(2, getMergePlayerInfo);
        }

        /// <summary>
        /// Executes the when get merge player information throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetMergePlayerInfo_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetMergePlayerInfo(It.IsAny<string>())).Throws(new Exception());

            //Act
            long getMergePlayerInfo = unimergeWebService.GetMergePlayerInfo(string.Empty);

            //Assert
            Assert.IsNotNull(getMergePlayerInfo);
            Assert.AreEqual(-1, getMergePlayerInfo);
        }

        /// <summary>
        /// Executes the when get inquiry status returns valid dataset.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetInquiryStatus_Returns_ValidDataset()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetInquiryStatus(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Returns(new System.Data.DataSet());

            //Act
            DataSet getInquiryStatus = unimergeWebService.GetInquiryStatus(string.Empty, 0, string.Empty);

            //Assert
            Assert.IsNotNull(getInquiryStatus);
        }

        /// <summary>
        /// Executes the when get inquiry status throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetInquiryStatus_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetInquiryStatus(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            DataSet getInquiryStatus = unimergeWebService.GetInquiryStatus(string.Empty, 0, string.Empty);

            //Assert
            Assert.IsNull(getInquiryStatus);
        }
        /// <summary>
        /// Executes the when get player details to merge returns valid dataset.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerDetailsToMerge_Returns_ValidDataset()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPlayerDetailsToMerge(It.IsAny<long>())).Returns(new System.Data.DataSet());

            //Act
            DataSet getPlayerDetailsToMerge = unimergeWebService.GetPlayerDetailsToMerge(0);

            //Assert
            Assert.IsNotNull(getPlayerDetailsToMerge);
        }

        /// <summary>
        /// Executes the when get player details to merge throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPlayerDetailsToMerge_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPlayerDetailsToMerge(It.IsAny<long>())).Throws(new Exception());

            //Act
            DataSet getPlayerDetailsToMerge = unimergeWebService.GetPlayerDetailsToMerge(0);

            //Assert
            Assert.IsNull(getPlayerDetailsToMerge);
        }

        /// <summary>
        /// Executes the when check merge status returns valid result.
        /// </summary>
        [TestMethod]
        public void Execute_When_CheckMergeStatus_Returns_ValidResult()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.CheckMergeStatus(It.IsAny<long>(), It.IsAny<long>())).Returns(2);

            //Act
            long checkMergeStatus = unimergeWebService.CheckMergeStatus(0, 0);

            //Assert
            Assert.IsNotNull(checkMergeStatus);
            Assert.AreEqual(2, checkMergeStatus);
        }

        /// <summary>
        /// Executes the when check merge status throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_CheckMergeStatus_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.CheckMergeStatus(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            long checkMergeStatus = unimergeWebService.CheckMergeStatus(0, 0);

            //Assert
            Assert.IsNotNull(checkMergeStatus);
            Assert.AreEqual(-1, checkMergeStatus);
        }

        /// <summary>
        /// Executes the when get property to merge returns valid dataset.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPropertyToMerge_Returns_ValidDataset()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPropertyToMerge(It.IsAny<long>(), It.IsAny<long>())).Returns(new System.Data.DataSet());

            //Act
            DataSet getPropertyToMerge = unimergeWebService.GetPropertyToMerge(0, 0);

            //Assert
            Assert.IsNotNull(getPropertyToMerge);
        }

        /// <summary>
        /// Executes the when get property to merge throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetPropertyToMerge_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPropertyToMerge(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            DataSet getPropertyToMerge = unimergeWebService.GetPropertyToMerge(0, 0);

            //Assert
            Assert.IsNotNull(getPropertyToMerge);
        }

        /// <summary>
        /// Executes the when insert merge session values returns valid result.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertMergeSessionValues_Returns_ValidResult()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.InsertMergeSessionValues(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long?>())).Returns(2);

            //Act
            long insertMergeSessionValues = unimergeWebService.InsertMergeSessionValues(string.Empty, 0, 0, string.Empty, 0, DateTimeOffset.MinValue, 0, 0, 0);

            //Assert
            Assert.IsNotNull(insertMergeSessionValues);
            Assert.AreEqual(2, insertMergeSessionValues);
        }

        /// <summary>
        /// Executes the when insert merge session values throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertMergeSessionValues_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.InsertMergeSessionValues(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long?>())).Throws(new Exception());

            //Act
            long insertMergeSessionValues = unimergeWebService.InsertMergeSessionValues(string.Empty, 0, 0, string.Empty, 0, DateTimeOffset.MaxValue, 0, 0, 0);

            //Assert
            Assert.IsNotNull(insertMergeSessionValues);
            Assert.AreEqual(-1, insertMergeSessionValues);
        }

        /// <summary>
        /// Executes the when get universal property identifier returns valid result.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetUniversalPropertyID_Returns_ValidResult()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetUniversalPropertyId()).Returns(2);

            //Act
            long getUniversalPropertyID = unimergeWebService.GetUniversalPropertyId();

            //Assert
            Assert.IsNotNull(getUniversalPropertyID);
            Assert.AreEqual(2, getUniversalPropertyID);
        }

        /// <summary>
        /// Executes the when get universal property identifier throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetUniversalPropertyID_Throws_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetUniversalPropertyId()).Throws(new Exception());

            //Act
            long getUniversalPropertyID = unimergeWebService.GetUniversalPropertyId();

            //Assert
            Assert.IsNotNull(getUniversalPropertyID);
            Assert.AreEqual(-1, getUniversalPropertyID);
        }
        /// <summary>
        /// Executes the when mrrge outbound runs without error.
        /// </summary>
        [TestMethod]
        public void Execute_When_MrrgeOutbound_Runs_WithoutError()
        {
            //Arrange
            unimergeWebService.MergeOutbound(0, 0, 0, 0, '\0', 0);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.MergeOutbound(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<long>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Executes the when insert merge inquiry session runs without error.
        /// </summary>
        [TestMethod]
        public void Execute_When_InsertMergeInquirySession_Runs_WithoutError()
        {
            //Arrange
            unimergeWebService.InsertMergeSessionValues(string.Empty, 0, 0, string.Empty, 0, DateTimeOffset.MinValue, 0, 0, 0);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.InsertMergeSessionValues(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long?>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Executes the get out bound inquiry status when return valid dataset.
        /// </summary>
        [TestMethod]
        public void Execute_GetOutBoundInquiryStatus_When_Return_Valid_Dataset()
        {
            //Arrange
            DataSet ds = null;
            _uniMergeServiceDAL.Setup(x => x.GetOutBoundInquiryStatus(It.IsAny<string>())).Returns(new DataSet { });

            //Act
            ds = unimergeWebService.GetOutBoundInquiryStatus(string.Empty);

            //Assert
            Assert.IsNotNull(ds);
        }

        /// <summary>
        /// Executes the get out bound inquiry status when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetOutBoundInquiryStatus_When_Throws_Exception()
        {
            //Arrange
            DataSet ds = null;
            _uniMergeServiceDAL.Setup(x => x.GetOutBoundInquiryStatus(It.IsAny<string>())).Throws(new Exception(SQL_EXCEPTION));

            //Act
            ds = unimergeWebService.GetOutBoundInquiryStatus(string.Empty);

            //Assert
            Assert.AreEqual(null, ds);
        }

        /// <summary>
        /// Executes the player deceased when return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_PlayerDeceased_When_Return_True()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.PlayerDeceased(It.IsAny<long>())).Returns(true);

            //Act
            bool deceased = unimergeWebService.PlayerDeceased(1);

            //Assert
            Assert.AreEqual(true, deceased);
        }

        /// <summary>
        /// Executes the player deceased when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_PlayerDeceased_When_Throws_Exception()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.PlayerDeceased(It.IsAny<long>())).Throws(new Exception());

            //Act
            bool deceased = unimergeWebService.PlayerDeceased(1);

            //Assert
            Assert.AreEqual(false, deceased);
        }

        /// <summary>
        /// Executes the player tier expired when return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_PlayerTierExpired_When_Return_True()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.PlayerTierExpired(It.IsAny<long>())).Returns(true);

            //Act
            bool tierExpired = unimergeWebService.PlayerTierExpired(1);

            //Assert
            Assert.AreEqual(true, tierExpired);
        }

        /// <summary>
        /// Executes the player tier expired when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_PlayerTierExpired_When_Throws_Exception()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.PlayerTierExpired(It.IsAny<long>())).Throws(new Exception());

            //Act
            bool tierExpired = unimergeWebService.PlayerTierExpired(1);

            //Assert
            Assert.AreEqual(false, tierExpired);
        }

        /// <summary>
        /// Executes the host validations when return true.
        /// </summary>
        [TestMethod]
        public void Execute_HostValidations_When_Return_True()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.HostValidations(It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool hostValidation = unimergeWebService.HostValidations(1, 1);

            //Assert
            Assert.AreEqual(true, hostValidation);
        }

        /// <summary>
        /// Executes the host validations when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_HostValidations_When_Throws_Exception()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.HostValidations(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool hostValidation = unimergeWebService.HostValidations(1, 1);

            //Assert
            Assert.AreEqual(false, hostValidation);
        }

        /// <summary>
        /// Executes the merge validate when successfull.
        /// </summary>
        [TestMethod]
        public void Execute_MergeValidate_When_Successfull()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.MergeValidate(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns("Success");

            //Act
            var mergeValidate = unimergeWebService.MergeValidate(1, 1, 1, 1, string.Empty);

            //Assert
            Assert.AreEqual("Success", mergeValidate);
        }

        /// <summary>
        /// Executes the merge validate when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_MergeValidate_When_Throws_Exception()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.MergeValidate(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            var mergeValidate = unimergeWebService.MergeValidate(1, 1, 1, 1, string.Empty);

            //Assert
            Assert.AreEqual(string.Empty, mergeValidate);
        }

        /// <summary>
        /// Executes the merge offers when return true.
        /// </summary>
        [TestMethod]
        public void Execute_MergeOffers_When_Return_True()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.MergeOffers(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool mergeOffers = unimergeWebService.MergeOffers(1, 1, 1, 1, 1, 1);

            //Assert
            Assert.AreEqual(true, mergeOffers);
        }

        /// <summary>
        /// Executes the merge offers when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_MergeOffers_When_Throws_Exception()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.MergeOffers(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool mergeOffers = unimergeWebService.MergeOffers(1, 1, 1, 1, 1, 1);

            //Assert
            Assert.AreEqual(false, mergeOffers);
        }

        /// <summary>
        /// Executes the merge history when return true.
        /// </summary>
        [TestMethod]
        public void Execute_MergeHistory_When_Return_Valid_Data()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.MergeHistory()).Returns(new List<MergeHistory>());

            //Act
            List<MergeHistory> mergeHistory = unimergeWebService.MergeHistory();

            //Assert
            Assert.IsNotNull(mergeHistory);
        }

        /// <summary>
        /// Executes the merge history when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_MergeHistory_When_Throws_Exception()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.MergeHistory()).Throws(new Exception());

            //Act
            List<MergeHistory> mergeHistory = unimergeWebService.MergeHistory();

            //Assert
            Assert.IsNotNull(mergeHistory);
            Assert.AreEqual(0, mergeHistory.Count);
        }


        /// <summary>
        /// Executes the insert merge failed when successfull.
        /// </summary>
        [TestMethod]
        public void Execute_InsertMergeFailed_When_Successfull()
        {
            //Arrange
            unimergeWebService.InsertMergeFailed(1, DateTimeOffset.MinValue, string.Empty, 0);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.InsertMergeFailed(It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<string>(), It.IsAny<long>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Executes the get enrollment type list when return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetEnrollmentTypeList_When_Return_Valid_Data()
        {
            //Arrange
            DataSet ds = null;
            _uniMergeServiceDAL.Setup(x => x.GetEnrollmentTypeList(It.IsAny<bool>(), It.IsAny<long>(), It.IsAny<long>())).Returns(new DataSet());

            //Act
            ds = unimergeWebService.GetEnrollmentTypeList(true, 1, 1);

            //Assert
            Assert.IsNotNull(ds);
        }

        /// <summary>
        /// Executes the get enrollment type list when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetEnrollmentTypeList_When_Throws_Exception()
        {
            //Arrange
            DataSet ds = null;
            _uniMergeServiceDAL.Setup(x => x.GetEnrollmentTypeList(It.IsAny<bool>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            ds = unimergeWebService.GetEnrollmentTypeList(true, 1, 1);

            //Assert
            Assert.AreEqual(null, ds);
        }

        /// <summary>
        /// Executes the get player external flags when return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerExternalFlags_When_Return_Valid_Data()
        {
            //Arrange
            DataSet ds = null;
            _uniMergeServiceDAL.Setup(x => x.GetPlayerExternalFlags(It.IsAny<long>(), It.IsAny<string>())).Returns(new DataSet());

            //Act
            ds = unimergeWebService.GetPlayerExternalFlags(1, string.Empty);

            //Assert
            Assert.IsNotNull(ds);
        }

        /// <summary>
        /// Executes the get player external flags when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerExternalFlags_When_Throws_Exception()
        {
            //Arrange
            DataSet ds = null;
            _uniMergeServiceDAL.Setup(x => x.GetPlayerExternalFlags(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            ds = unimergeWebService.GetPlayerExternalFlags(1, string.Empty);

            //Assert
            Assert.AreEqual(null, ds);
        }

        /// <summary>
        /// Executes the usp uc pl external flags add when successfull.
        /// </summary>
        [TestMethod]
        public void Execute_USP_UC_PL_ExternalFlags_Add_When_Successfull()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.USP_UC_PL_ExternalFlags_Add(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(2);

            //Act
            long externalFlag = unimergeWebService.AddExternalFlags(1, 1, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            //Assert
            Assert.AreEqual(2, externalFlag);
        }

        /// <summary>
        /// Executes the usp uc pl external flags add when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_USP_UC_PL_ExternalFlags_Add_When_Throws_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.USP_UC_PL_ExternalFlags_Add(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            long externalFlag = unimergeWebService.AddExternalFlags(1, 1, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            //Assert
            Assert.AreEqual(-1, externalFlag);
        }

        /// <summary>
        /// Executes the get property by property identifier when return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetPropertyByPropID_When_Return_Valid_Data()
        {
            //Arrange
            DataSet ds = null;
            _uniMergeServiceDAL.Setup(x => x.GetPropertyByPropID(It.IsAny<long>())).Returns(new DataSet());

            //Act
            ds = unimergeWebService.GetPropertyByPropID(1);

            //Assert
            Assert.IsNotNull(ds);
        }

        /// <summary>
        /// Executes the get property by property identifier when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetPropertyByPropID_When_Throws_Exception()
        {
            //Arrange
            DataSet ds = null;
            _uniMergeServiceDAL.Setup(x => x.GetPropertyByPropID(It.IsAny<long>())).Throws(new Exception());

            //Act
            ds = unimergeWebService.GetPropertyByPropID(1);

            //Assert
            Assert.AreEqual(null, ds);
        }

        /// <summary>
        /// Executes the usp uc pl external flags get when return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_USP_UC_PL_ExternalFlags_Get_When_Return_Valid_Data()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.USP_UC_PL_ExternalFlags_Get(It.IsAny<long>(), It.IsAny<long>())).Returns(new List<ExternalPlayerFlag>());

            //Act
            List<ExternalPlayerFlag> externalFlags = unimergeWebService.GetExternalFlags(1, 1);

            //Assert
            Assert.IsNotNull(externalFlags);
        }

        /// <summary>
        /// Executes the usp uc pl external flags get when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_USP_UC_PL_ExternalFlags_Get_When_Throws_Exception()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.USP_UC_PL_ExternalFlags_Get(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            List<ExternalPlayerFlag> externalFlags = unimergeWebService.GetExternalFlags(1, 1);

            //Assert
            Assert.IsNotNull(externalFlags);
            Assert.AreEqual(0, externalFlags.Count);
        }

        /// <summary>
        /// Executes the get player address when return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerAddress_When_Return_Valid_Data()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.GetPlayerAddress(It.IsAny<long>())).Returns(new List<PlayerAddress>());

            //Act
            List<PlayerAddress> playerAddress = unimergeWebService.GetPlayerAddress(1);

            //Assert
            Assert.IsNotNull(playerAddress);
        }

        /// <summary>
        /// Executes the get player address when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerAddress_When_Throws_Exception()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.GetPlayerAddress(It.IsAny<long>())).Throws(new Exception());

            //Act
            List<PlayerAddress> playerAddress = unimergeWebService.GetPlayerAddress(1);

            //Assert
            Assert.IsNotNull(playerAddress);
            Assert.AreEqual(0, playerAddress.Count);
        }

        /// <summary>
        /// Executes the load domains when return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_LoadDomains_When_Return_Valid_Data()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.LoadDomains()).Returns(new List<DomainInfo>());

            //Act
            List<DomainInfo> domainInfo = unimergeWebService.LoadDomains();

            //Assert
            Assert.IsNotNull(domainInfo);
        }

        /// <summary>
        /// Executes the load domains when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_LoadDomains_When_Throws_Exception()
        {
            //Arrange

            _uniMergeServiceDAL.Setup(x => x.LoadDomains()).Throws(new Exception());

            //Act
            List<DomainInfo> domainInfo = unimergeWebService.LoadDomains();

            //Assert
            Assert.IsNotNull(domainInfo);
            Assert.AreEqual(0, domainInfo.Count);
        }

        /// <summary>
        /// Executes the authorize user when successfull.
        /// </summary>
        [TestMethod]
        public void Execute_AuthorizeUser_When_Successfull()
        {
            //Arrange
            string groupList = null;
            List<string> permissions = null;
            bool isRestrictTransaction = false;
            long defaultProperty = 0;
            _uniMergeServiceDAL.Setup(x => x.AuthorizeUser(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), out permissions, out defaultProperty, out isRestrictTransaction, It.IsAny<string>(), It.IsAny<List<ActiveDirectoryGroupInfo>>())).Returns(true);
            var httpContext = new Mock<HttpContext>();
            httpContext.Setup(x => x.Connection.RemoteIpAddress).Returns(new IPAddress(16885952));
            //Act
            bool authorizeUser = unimergeWebService.AuthorizeUser(string.Empty, string.Empty, string.Empty,  out permissions, out defaultProperty, out isRestrictTransaction, new List<ActiveDirectoryGroupInfo>(), httpContext.Object);

            //Assert
            Assert.IsNotNull(authorizeUser);
            Assert.AreEqual(true, authorizeUser);
        }

        /// <summary>
        /// Executes the authorize user when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_AuthorizeUser_When_ThrowsException()
        {
            //Arrange
            string groupList = null;
            List<string> permissions = null;
            bool isRestrictTransaction = false;
            long defaultProperty = 0;
            var httpContext = new Mock<HttpContext>();
            httpContext.Setup(x => x.Connection.RemoteIpAddress).Returns(new IPAddress(16885952));
            _uniMergeServiceDAL.Setup(x => x.AuthorizeUser(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), out permissions, out defaultProperty, out isRestrictTransaction, It.IsAny<string>(), It.IsAny<List<ActiveDirectoryGroupInfo>>())).Throws(new Exception());


            //Act
            bool authorizeUser = unimergeWebService.AuthorizeUser(string.Empty, string.Empty, string.Empty, out permissions, out defaultProperty, out isRestrictTransaction, new List<ActiveDirectoryGroupInfo>(), httpContext.Object);

            //Assert
            Assert.IsNotNull(authorizeUser);
            Assert.AreEqual(false, authorizeUser);
        }

        /// <summary>
        /// Executes the ad group user property access when return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_ADGroupUserPropertyAccess_When_Return_Valid_Data()
        {
            //Arrange
            DataSet ds = null;
            _uniMergeServiceDAL.Setup(x => x.ADGroupUserPropertyAccess(It.IsAny<string>())).Returns(new DataSet());

            //Act
            ds = unimergeWebService.ADGroupUserPropertyAccess(string.Empty);

            //Assert
            Assert.IsNotNull(ds);
        }

        /// <summary>
        /// Executes the ad group user property access when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_ADGroupUserPropertyAccess_When_ThrowsException()
        {
            //Arrange
            DataSet ds = null;
            _uniMergeServiceDAL.Setup(x => x.ADGroupUserPropertyAccess(It.IsAny<string>())).Throws(new Exception());

            //Act
            ds = unimergeWebService.ADGroupUserPropertyAccess(string.Empty);

            //Assert
            Assert.AreEqual(null, ds);
        }

        /// <summary>
        /// Executes the when override log login result successfull.
        /// </summary>
        [TestMethod]
        public void Execute_When_OverrideLogLoginResult_Successfull()
        {
            //Arrange
            unimergeWebService.OverrideLogLoginResult(string.Empty, string.Empty, string.Empty, 0, string.Empty);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.OverrideLogLoginResult(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Executes the when add update user login successfull.
        /// </summary>
        [TestMethod]
        public void Execute_When_AddUpdateUserLogin_Successfull()
        {
            //Arrange
            unimergeWebService.AddUpdateUserLogin(string.Empty, string.Empty);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.AddUpdateUserLogin(It.IsAny<string>(), It.IsAny<string>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Executes the get property play successfull.
        /// </summary>
        [TestMethod]
        public void Execute_GetPropPlay_Successfull()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPropPlay(It.IsAny<long>())).Returns(SUCCESS);

            //Act
            string result = unimergeWebService.GetPropPlay(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(SUCCESS, result);
        }

        /// <summary>
        /// Executes the get property play throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetPropPlay_ThrowsException()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPropPlay(It.IsAny<long>())).Throws(new Exception());

            //Act
            string result = unimergeWebService.GetPropPlay(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(string.Empty, result);
        }

        /// <summary>
        /// Executes the get player image successfull.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerImage_Successfull()
        {
            //Arrange
            byte[] bt;
            _uniMergeServiceDAL.Setup(x => x.GetPlayerImage(It.IsAny<long>(), It.IsAny<string>())).Returns(new byte[1]);

            //Act
            bt = unimergeWebService.GetPlayerImage(1, string.Empty);

            //Assert
            Assert.IsNotNull(bt);
        }

        /// <summary>
        /// Executes the get configuration information successfull.
        /// </summary>
        [TestMethod]
        public void Execute_GetConfigInfo_Successfull()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.Get(It.IsAny<string>())).Returns(new ConfigInfo());

            //Act
            var configInfo = unimergeWebService.GetConfigInfo(string.Empty);

            //Assert
            Assert.IsNotNull(configInfo);
        }

        /// <summary>
        /// Executes the insert update merge action successfull.
        /// </summary>
        [TestMethod]
        public void Execute_InsertUpdateMergeAction_Successfull()
        {
            //Arrange
            MergeTransactionDetail _mergeTransactionDetail = new MergeTransactionDetail();
            _mergeTransactionDetail.SurvivorPlayerId = 100000;
            _mergeTransactionDetail.PropertyId = 1;

            _uniMergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);

            //Act
            long result = unimergeWebService.InsertUpdateMergeAction(_mergeTransactionDetail, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes the insert update merge action throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_InsertUpdateMergeAction_ThrowsException()
        {
            //Arrange
            MergeTransactionDetail _mergeTransactionDetail = new MergeTransactionDetail();
            _mergeTransactionDetail.SurvivorPlayerId = 100000;
            _mergeTransactionDetail.PropertyId = 1;

            _uniMergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            long result = unimergeWebService.InsertUpdateMergeAction(_mergeTransactionDetail, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(-1, result);
        }

        /// <summary>
        /// Executes the insert update merge detail successfull.
        /// </summary>
        [TestMethod]
        public void Execute_InsertUpdateMergeDetail_Successfull()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.InsertUpdateMergeDetail(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(1);

            //Act
            long result = unimergeWebService.InsertUpdateMergeDetail(1, 1, DateTimeOffset.MinValue, string.Empty, String.Empty, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes the insert update merge detail throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_InsertUpdateMergeDetail_ThrowsException()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.InsertUpdateMergeDetail(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            long result = unimergeWebService.InsertUpdateMergeDetail(1, 1, DateTimeOffset.MinValue, string.Empty, String.Empty, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(-1, result);
        }

        /// <summary>
        /// Executes the get merge detail successfull.
        /// </summary>
        [TestMethod]
        public void Execute_GetMergeDetail_Successfull()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetMergeDetail(It.IsAny<long>(), It.IsAny<long>())).Returns(new List<MergeTransactionDetail>());

            //Act
            List<MergeTransactionDetail> mergeTransactiondetail = unimergeWebService.GetMergeDetail(1, 1);

            //Assert
            Assert.IsNotNull(mergeTransactiondetail);
        }


        /// <summary>
        /// Executes the merge promo achievers throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_MergePromoAchievers_ThrowsException()
        {
            //Arrange
            //MergeTransactionDetail _mergeTransactionDetail = new MergeTransactionDetail();
            //_mergeTransactionDetail.SurvivorPlayerId = 100000;
            //_mergeTransactionDetail.PropertyId = 1;


            ////Act
            //bool result = unimergeWebService.MergePromoAchievers(_mergeTransactionDetail, 1);

            ////Assert
            //Assert.IsNotNull(result);
            //Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the insert merge failed for validation successfull.
        /// </summary>
        [TestMethod]
        public void Exec_InsertMergeFailedForValidation_Successfull()
        {
            //Arrange
            unimergeWebService.InsertMergeFailedForValidation(1, 1, string.Empty, 1, string.Empty, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.InsertMergeFailedForValidation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long?>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Executes the get property list for foreign enrollment successfull.
        /// </summary>
        [TestMethod]
        public void Execute_GetPropertyListForForeignEnrollment_Successfull()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPropertyListForForeignEnrollment(It.IsAny<long>())).Returns(new List<PropertyInfo>());

            //Act
            List<PropertyInfo> _propInfo = unimergeWebService.GetPropertyListForForeignEnrollment(1);

            //Assert
            Assert.IsNotNull(_propInfo);
        }

        /// <summary>
        /// Executes the get property list for foreign enrollment throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetPropertyListForForeignEnrollment_ThrowsException()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPropertyListForForeignEnrollment(It.IsAny<long>())).Throws(new Exception());

            //Act
            List<PropertyInfo> _propInfo = unimergeWebService.GetPropertyListForForeignEnrollment(1);

            //Assert
            Assert.IsNull(_propInfo);
            Assert.AreEqual(null, _propInfo);
        }

        /// <summary>
        /// Freezes the player promo account successfull.
        /// </summary>
        [TestMethod]
        public void FreezePlayerPromoAccount_Successfull()
        {
            //Arrange
            _balanceDAL.Setup(x => x.FreezePlayerPromoAccount(It.IsAny<List<PlayerPromoAccount>>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<BucketType>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new List<PlayerPromoAccount>());

            //Act
            List<PlayerPromoAccount> promoAccount = unimergeWebService.FreezePlayerPromoAccount(new List<PlayerPromoAccount>(), 1, string.Empty, BucketType.Promo, true);

            //Assert
            Assert.IsNotNull(promoAccount);
        }

        /// <summary>
        /// Freezes the player promo account throws exception.
        /// </summary>
        [TestMethod]
        public void FreezePlayerPromoAccount_ThrowsException()
        {
            //Arrange
            _balanceDAL.Setup(x => x.FreezePlayerPromoAccount(It.IsAny<List<PlayerPromoAccount>>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<BucketType>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>())).Throws(new Exception());

            //Act
            List<PlayerPromoAccount> promoAccount = unimergeWebService.FreezePlayerPromoAccount(new List<PlayerPromoAccount>(), 1, string.Empty, BucketType.Promo, true);

            //Assert
            Assert.IsNull(promoAccount);
            Assert.AreEqual(null, promoAccount);
        }

        /// <summary>
        /// Executes the get permissions success.
        /// </summary>
        [TestMethod]
        public void Execute_GetPermissions_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPermissions(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(new List<string>());

            //Act
            List<string> result = unimergeWebService.GetPermissions(string.Empty, string.Empty, string.Empty, false);

            //Assert
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Executes the get permissions throws error.
        /// </summary>
        [TestMethod]
        public void Execute_GetPermissions_ThrowsError()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetPermissions(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())).Throws(new Exception());

            //Act
            List<string> result = unimergeWebService.GetPermissions(string.Empty, string.Empty, string.Empty, false);

            //Assert
            Assert.IsNull(result);
            Assert.AreEqual(null, result);
        }

        /// <summary>
        /// Executes the insert merge inquiry action success.
        /// </summary>
        [TestMethod]
        public void Execute_InsertMergeInquiryAction_Success()
        {
            //Arrange
            unimergeWebService.InsertMergeInquiryAction(1, 1, '\0', '\0', 1, '\0', 1, '\0');

            //Assert
            _uniMergeServiceDAL.Verify(x => x.InsertMergeInquiryAction(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<char>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<long>(), It.IsAny<char>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Executes the freeze bucket balance success.
        /// </summary>
        [TestMethod]
        public void Execute_FreezeBucketBalance_Success()
        {
            //Arrange
            unimergeWebService.FreezeBucketBalance(1, DateTime.Now, 1, DateTime.Now, string.Empty);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.FreezeBucketBalance(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<string>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Executes the get merge detail throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetMergeDetail_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetMergeDetail(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            List<MergeTransactionDetail> mergeTransactiondetail = unimergeWebService.GetMergeDetail(1, 1);

            //Assert
            Assert.IsNotNull(mergeTransactiondetail);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        [TestMethod]
        public void Execute_GetConfigInfo_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.Get(It.IsAny<string>())).Throws(new Exception());

            //Act
            var configInfo = unimergeWebService.GetConfigInfo(string.Empty);

            //Assert
            Assert.IsNotNull(configInfo);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the get player image error.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerImage_Error()
        {
            //Arrange
            byte[] bt;
            _uniMergeServiceDAL.Setup(x => x.GetPlayerImage(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            bt = unimergeWebService.GetPlayerImage(1, string.Empty);

            //Assert
            Assert.IsNotNull(bt);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the when override log login result error.
        /// </summary>
        [TestMethod]
        public void Execute_When_OverrideLogLoginResult_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.OverrideLogLoginResult(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Throws(new Exception());

            //Act
            unimergeWebService.OverrideLogLoginResult(string.Empty, string.Empty, string.Empty, 1, string.Empty);

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the when merge outbound error.
        /// </summary>
        [TestMethod]
        public void Execute_When_MergeOutbound_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeOutbound(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            unimergeWebService.MergeOutbound(0, 0, 0, 0, '\0', 0);

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the insert merge inquiry action error.
        /// </summary>
        [TestMethod]
        public void Execute_InsertMergeInquiryAction_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.InsertMergeInquiryAction(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<char>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<long>(), It.IsAny<char>())).Throws(new Exception());

            //Act
            unimergeWebService.InsertMergeInquiryAction(1, 1, '\0', '\0', 1, '\0', 1, '\0');

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the insert merge failed when error.
        /// </summary>
        [TestMethod]
        public void Execute_InsertMergeFailed_When_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.InsertMergeFailed(It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<string>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            unimergeWebService.InsertMergeFailed(1, DateTimeOffset.MinValue, string.Empty, 0);

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }


        /// <summary>
        /// Executes the freeze bucket balance error.
        /// </summary>
        [TestMethod]
        public void Execute_FreezeBucketBalance_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.FreezeBucketBalance(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            unimergeWebService.FreezeBucketBalance(1, DateTime.Now, 1, DateTime.Now, string.Empty);

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the when add update user login error.
        /// </summary>
        [TestMethod]
        public void Execute_When_AddUpdateUserLogin_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.AddUpdateUserLogin(It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            unimergeWebService.AddUpdateUserLogin(string.Empty, string.Empty);

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the insert merge failed for validation error.
        /// </summary>
        [TestMethod]
        public void Exec_InsertMergeFailedForValidation_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.InsertMergeFailedForValidation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long?>())).Throws(new Exception());

            //Act
            unimergeWebService.InsertMergeFailedForValidation(1, 1, string.Empty, 1, string.Empty, 1, 1);

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the get all active transactions error.
        /// </summary>
        [TestMethod]
        public void Exec_GetAllActiveTransactions_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            unimergeWebService.GetAllActiveTransactions(1, 1, '\0', 1, 1, string.Empty);

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the get merge session history.
        /// </summary>
        [TestMethod]
        public void Exec_GetMergeSessionHistory()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, null, null)).Returns(new List<MergeEnquiryHistory> { new MergeEnquiryHistory { Status = "Test", MassMergeId = 1, VictimPlayerUniversalId = "CX0000000001", SurvivorPlayerUniversalId = "CX0000000002" } });

            //Act
            List<MergeEnquiryHistory> lstMergeEnquiryHistory = unimergeWebService.GetMergeSessionHistory(0, 0, 0, string.Empty, null, null, null, 0, out totalRecords, null, null);

            //Assert
            Assert.IsNotNull(lstMergeEnquiryHistory);
            Assert.IsTrue(lstMergeEnquiryHistory.Any());
            Assert.AreEqual("Test", lstMergeEnquiryHistory[0].Status);
            Assert.AreEqual(1, lstMergeEnquiryHistory[0].MassMergeId);
            Assert.AreEqual("CX0000000001", lstMergeEnquiryHistory[0].VictimPlayerUniversalId);
            Assert.AreEqual("CX0000000002", lstMergeEnquiryHistory[0].SurvivorPlayerUniversalId);
        }

        /// <summary>
        /// Executes the get merge session history error.
        /// </summary>
        [TestMethod]
        public void Exec_GetMergeSessionHistory_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, null, null)).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            List<MergeEnquiryHistory> lstMergeEnquiryHistory = unimergeWebService.GetMergeSessionHistory(0, 0, 0, string.Empty, null, null, null, 0, out totalRecords, null, null);

            //Assert
            Assert.IsFalse(lstMergeEnquiryHistory.Any());
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the get user list.
        /// </summary>
        [TestMethod]
        public void Exec_GetUserList()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetUserList()).Returns(new List<string> { "Test" });

            //Act
            List<string> lstUsers = unimergeWebService.GetUserList();

            //Assert
            Assert.IsNotNull(lstUsers);
            Assert.IsTrue(lstUsers.Any());
            Assert.AreEqual("Test", lstUsers[0]);
        }

        /// <summary>
        /// Executes the get user list error.
        /// </summary>
        [TestMethod]
        public void Exec_GetUserList_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetUserList()).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));

            //Act
            List<string> lstUsers = unimergeWebService.GetUserList();

            //Assert
            Assert.IsFalse(lstUsers.Any());
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes the get mass merge identifier.
        /// </summary>
        [TestMethod]
        public void Exec_GetMassMergeID()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetMassMergeID(It.IsAny<int>())).Returns(1);

            //Act
            long result = unimergeWebService.GetMassMergeID(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes the get mass merge identifier error.
        /// </summary>
        [TestMethod]
        public void Exec_GetMassMergeID_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetMassMergeID(It.IsAny<int>())).Throws(new Exception());

            //Act
            long result = unimergeWebService.GetMassMergeID(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(-1, result);
        }

        /// <summary>
        /// Executes the merge event block.
        /// </summary>
        [TestMethod]
        public void Exec_MergeEventBlock()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeEventBlock(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool result = unimergeWebService.MergeEventBlock(1, 1, 1, 1, 1, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the merge event block error.
        /// </summary>
        [TestMethod]
        public void Exec_MergeEventBlock_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeEventBlock(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool result = unimergeWebService.MergeEventBlock(1, 1, 1, 1, 1, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the merge transportation management.
        /// </summary>
        [TestMethod]
        public void Exec_MergeTransportationManagement()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeTransportationManagement(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);

            //Act
            bool result = unimergeWebService.MergeTransportationManagement(1, 1, 1, 1, 1, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the merge transportation management error.
        /// </summary>
        [TestMethod]
        public void Exec_MergeTransportationManagement_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.MergeTransportationManagement(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            bool result = unimergeWebService.MergeTransportationManagement(1, 1, 1, 1, 1, 1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the un merge achievers success.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeAchievers_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergeAchievers(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
            //Act
            unimergeWebService.UnMergeAchievers(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergeAchievers(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Executes the un merge achievers exception.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeAchievers_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergeAchievers(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            unimergeWebService.UnMergeAchievers(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergeAchievers(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
        }


        /// <summary>
        /// Executes the un merge buckets success.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeBuckets_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>()));
            //Act
            unimergeWebService.UnMergeBuckets(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Executes the un merge buckets exception.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeBuckets_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            unimergeWebService.UnMergeBuckets(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>()), Times.Once);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
        }


        /// <summary>
        /// Executes the un merge comp points success.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeCompPoints_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergeCompPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
            //Act
            unimergeWebService.UnMergeCompPoints(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergeCompPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Executes the un merge comp points exception.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeCompPoints_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergeCompPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            unimergeWebService.UnMergeCompPoints(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergeCompPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
        }


        /// <summary>
        /// Executes the un merge personal information success.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergePersonalInfo_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergePersonalInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
            //Act
            unimergeWebService.UnMergePersonalInfo(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergePersonalInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Executes the un merge personal information exception.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergePersonalInfo_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergePersonalInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            unimergeWebService.UnMergePersonalInfo(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergePersonalInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
        }


        /// <summary>
        /// Executes the un merge promotions success.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergePromotions_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergePromotions(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
            //Act
            unimergeWebService.UnMergePromotions(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergePromotions(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Executes the un merge promotions exception.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergePromotions_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergePromotions(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            unimergeWebService.UnMergePromotions(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergePromotions(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
        }


        /// <summary>
        /// Executes the un merge tier points success.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeTierPoints_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
            //Act
            unimergeWebService.UnMergeTierPoints(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Executes the un merge tier points exception.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeTierPoints_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            unimergeWebService.UnMergeTierPoints(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
        }


        /// <summary>
        /// Executes the un merge promo success.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergePromo_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergePromo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
            //Act
            unimergeWebService.UnMergePromo(1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergePromo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Executes the un merge promo exception.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergePromo_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergePromo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            unimergeWebService.UnMergePromo(1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergePromo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
        }

        /// <summary>
        /// Executes the un merge rating trips success.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeRatingTrips_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergeRatingTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
            //Act
            unimergeWebService.UnMergeRatingTrips(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergeRatingTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Executes the un merge rating trips exception.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeRatingTrips_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergeRatingTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            unimergeWebService.UnMergeRatingTrips(1, 1, 1, 1, 1, 1, 1);

            //Assert
            _uniMergeServiceDAL.Verify(x => x.UnMergeRatingTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
        }

        /// <summary>
        /// Executes the get victim identifier from survivor identifier success.
        /// </summary>
        [TestMethod]
        public void Exec_GetVictimIDFromSurvivorID_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetVictimIDFromSurvivorID(It.IsAny<long>())).Returns("test");
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            string result = unimergeWebService.GetVictimIDFromSurvivorID(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("test", result);
        }

        /// <summary>
        /// Executes the get victim identifier from survivor identifier exception.
        /// </summary>
        [TestMethod]
        public void Exec_GetVictimIDFromSurvivorID_Exception()
        {

            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetVictimIDFromSurvivorID(It.IsAny<long>())).Throws(new Exception { Source = "Moq" });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            string result = unimergeWebService.GetVictimIDFromSurvivorID(1);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(string.Empty, result);
        }

        /// <summary>
        /// Executes the un merge validate success.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeValidate_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergeValidate(It.IsAny<long>())).Returns("Error Message");
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            string errorMessage = unimergeWebService.UnMergeValidate(1);

            //Assert
            Assert.IsNotNull(errorMessage);
            Assert.AreEqual("Error Message", errorMessage);
        }

        /// <summary>
        /// Executes the un merge validate exception.
        /// </summary>
        [TestMethod]
        public void Exec_UnMergeValidate_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.UnMergeValidate(It.IsAny<long>())).Throws(new Exception { });
            _logger.Setup(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()));
            //Act
            string errorMessage = unimergeWebService.UnMergeValidate(1);

            //Assert
            Assert.IsNotNull(errorMessage);
            Assert.AreEqual(string.Empty, errorMessage);
        }

        /// <summary>
        /// Tests the get all active properties correct result.
        /// </summary>
        [TestMethod]
        public void Test_GetAllActiveProperties_CorrectResult()
        {
            // Arrange 
            DataSet dataset = new DataSet() { };
            dataset.Tables.Add(new DataTable());
            DataTable table = dataset.Tables[0];
            DataRow row = table.NewRow();
            table.Rows.Add(row);
            _uniMergeServiceDAL.Setup(x => x.GetAllActiveProperties()).Returns(dataset);

            // Act
            DataSet result = unimergeWebService.GetAllActiveProperties();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(dataset, result);
        }

        /// <summary>
        /// Tests the get all active properties exception thrown.
        /// </summary>
        [TestMethod]
        public void Test_GetAllActiveProperties_ExceptionThrown()
        {
            // Arrange 
            _uniMergeServiceDAL.Setup(x => x.GetAllActiveProperties()).Throws(new ArgumentNullException());

            // Act
            DataSet result = unimergeWebService.GetAllActiveProperties();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Tables.Count);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Tests the convert from nine digit player identifier when9 digit then11 digit.
        /// </summary>
        [TestMethod]
        public void Test_ConvertFromNineDigitPlayerID_When9Digit_Then11Digit()
        {
            // Arrange 
            string digit9PlayerId = "000000001";
            string digit11PlayerId = "PS000000001";
            _uniMergeServiceDAL.Setup(x => x.ConvertFromNineDigitPlayerID(digit9PlayerId)).Returns(digit11PlayerId);

            // Act
            string result = unimergeWebService.ConvertFromNineDigitPlayerID(digit9PlayerId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(digit11PlayerId, result);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Never);
        }

        /// <summary>
        /// Tests the convert from nine digit player identifier when empty then exception.
        /// </summary>
        [TestMethod]
        public void Test_ConvertFromNineDigitPlayerID_WhenEmpty_ThenException()
        {
            // Arrange 
            _uniMergeServiceDAL.Setup(x => x.ConvertFromNineDigitPlayerID(string.Empty)).Throws(new ArgumentNullException());

            // Act
            string result = unimergeWebService.ConvertFromNineDigitPlayerID(string.Empty);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(string.IsNullOrEmpty(result));
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        /// <summary>
        /// Executes Is Player Has Frozen Group success.
        /// </summary>
        [TestMethod]
        public void Exec_IsPlayerHasFrozenGroup_Success()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetGroupsWherePlayerIsRedeemer(It.IsAny<long>())).Returns(new List<int>() { 101 });
            _uniMergeServiceDAL.Setup(x => x.GetGroupFrozenBuckets(It.IsAny<List<int>>())).Returns(new List<GroupFrozenBucket>() { new GroupFrozenBucket() { GroupMasterID = 101 } });
            //Act
            bool isFrozen = unimergeWebService.IsPlayerHasFrozenGroup(201);

            //Assert
            Assert.AreEqual(true, isFrozen);
        }

        /// <summary>
        /// Executes Is Player Has Frozen Group exception.
        /// </summary>
        [TestMethod]
        public void Exec_IsPlayerHasFrozenGroup_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.GetGroupsWherePlayerIsRedeemer(It.IsAny<long>())).Throws(new Exception { });

            //Act
            bool isFrozen = unimergeWebService.IsPlayerHasFrozenGroup(201);

            //Assert
            Assert.AreEqual(false, isFrozen);
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _uniMergeServiceDAL = null;
            _logger = null;
        }
        #endregion
    }
}

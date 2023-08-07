using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using BUSINESS.Manager;
using System.Collections.Generic;
using Entity;

namespace UnitTests.Manager
{
    [TestClass]
    public class DashBoardBucketAwardManagerTest
    {
        #region Private Variables

        private Mock<IDashboardBucketAwardDAL> _dashboardBucketAwardDAL = null;
        private DashBoardBucketAwardManager _dashBoardBucketAwardManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dashboardBucketAwardDAL = new Mock<IDashboardBucketAwardDAL>();
            _dashBoardBucketAwardManager = new DashBoardBucketAwardManager(_dashboardBucketAwardDAL.Object);
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the Get Bucket Award when return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetBucketAward_When_ValidData()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetBucketAward(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(),
                It.IsAny<int>(), It.IsAny<List<short>>(), It.IsAny<List<int>>(), It.IsAny<string>())).Returns(new List<BucketAward>());

            //Act
            var actual = _dashBoardBucketAwardManager.GetBucketAward(1, "", false, 1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Executes when Get Bucket Award list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_getPropAndPropGroupByPropIdList_Throws_Exception()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetBucketAward(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), 
                It.IsAny<int>(), It.IsAny<List<short>>(), It.IsAny<List<int>>(), It.IsAny<string>())).Throws(new Exception("SQL Exception"));

            //Act
            List<BucketAward> lst = null;
            try
            {
                lst = _dashBoardBucketAwardManager.GetBucketAward(1, "", false, 1, 1);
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
        /// Executes when the Get Bucket Award Reason return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetBucketAwardReason_When_Return_ValidData()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetBucketAwardReason()).Returns(new DataSet());

            //Act
            var actual = _dashBoardBucketAwardManager.GetBucketAwardReason();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Bucket Award Reason throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetBucketAwardReason_Throws_Exception()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetBucketAwardReason()).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardBucketAwardManager.GetBucketAwardReason();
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
        /// Executes when the Get Not Assigned BucketAward return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetNotAssignedBucketAward_When_ValidData()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetNotAssignedBucketAward(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>(), 
                It.IsAny<int>(), It.IsAny<bool?>(), It.IsAny<List<short>>(), It.IsAny<List<int>>(), It.IsAny<string>(), 
                It.IsAny<DateTime?>(), It.IsAny<DateTime?>(),It.IsAny<List<long>>(), It.IsAny<bool?>(), It.IsAny<bool>())).Returns(new List<BucketAward>());

            //Act
            var actual = _dashBoardBucketAwardManager.GetNotAssignedBucketAward(1, "", 1, 1,null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Executes when Get Bucket Award list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetNotAssignedBucketAward_Throws_Exception()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetNotAssignedBucketAward(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>(), 
                It.IsAny<int>(), It.IsAny<bool?>(), It.IsAny<List<short>>(), It.IsAny<List<int>>(), It.IsAny<string>(), It.IsAny<DateTime?>(), 
                It.IsAny<DateTime?>(), It.IsAny<List<long>>(), It.IsAny<bool?>(), It.IsAny<bool>())).Throws(new Exception("SQL Exception"));

            //Act
            List<BucketAward> lst = null;
            try
            {
                lst = _dashBoardBucketAwardManager.GetNotAssignedBucketAward(1, "", 1, 1,null);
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
        /// Executes when the Get Bucket Award Transaction  by bucket Award Id return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetBucketAwardTransaction_When_Return_ValidData()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetBucketAwardTransaction(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _dashBoardBucketAwardManager.GetBucketAwardTransaction(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Bucket Award Transaction by bucket Award Id throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetBucketAwardTransaction_Throws_Exception()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetBucketAwardTransaction(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardBucketAwardManager.GetBucketAwardTransaction(1);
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
        /// Executes when the Get By BucketAward ID return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetByBucketAwardID_When_Return_ValidData()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.USP_UC_PL_BucketAward_GetByBucketAwardID(It.IsAny<long?>(), It.IsAny<long?>())).Returns(new DataSet());

            //Act
            var actual = _dashBoardBucketAwardManager.GetByBucketAwardID(1,1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes when Get By Bucket Award ID throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetByBucketAwardID_Throws_Exception()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.USP_UC_PL_BucketAward_GetByBucketAwardID(It.IsAny<long?>(), It.IsAny<long?>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardBucketAwardManager.GetByBucketAwardID(1,1);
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
        /// Executes when the Add Award To Player return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_AddAwardToPlayer_When_Return_ValidData()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.usp_UC_PL_BucketAward_Insert(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(1);

            //Act
            long result = -1;
            result = _dashBoardBucketAwardManager.AddAwardToPlayer(1, 1, 1, 1,  DateTime.Now, DateTime.Now);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes when Add Award To Player throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_AddAwardToPlayer_Throws_Exception()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.usp_UC_PL_BucketAward_Insert(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime>())).Throws(new Exception("SQL Exception"));

            //Act
            long result = -1;
            try
            {
                result = _dashBoardBucketAwardManager.AddAwardToPlayer(1, 1, 1, 1, DateTime.Now, DateTime.Now);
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
        /// Executes when the Get Void Uploaded Award Batch return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetVoidUploadedAwardBatch_When_Return_ValidData()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetVoidUploadedAwardBatch(It.IsAny<long?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new DataSet());

            //Act
            var actual = _dashBoardBucketAwardManager.GetVoidUploadedAwardBatch(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Void Uploaded Award Batch throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetVoidUploadedAwardBatch_Throws_Exception()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetVoidUploadedAwardBatch(It.IsAny<long?>(), It.IsAny<int>(), It.IsAny<int>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardBucketAwardManager.GetVoidUploadedAwardBatch(null);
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
        /// Executes when the Get Bucket Award Exculsion return valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetBucketAwardExculsion_When_Return_ValidData()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetBucketAwardExculsion(It.IsAny<long>(), It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _dashBoardBucketAwardManager.GetBucketAwardExculsion(1,1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Executes when Get Bucket Award Exculsion throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetBucketAwardExculsion_Throws_Exception()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.GetBucketAwardExculsion(It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _dashBoardBucketAwardManager.GetBucketAwardExculsion(1,1);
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
        /// Executes when Get Bucket Award Exculsion throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_usp_UC_X_Property_CurrentDatetime_Throws_Exception()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.usp_UC_X_Property_CurrentDatetime(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act             
            try
            {
                DateTime dt = _dashBoardBucketAwardManager.usp_UC_X_Property_CurrentDatetime(1);
            }
            catch (Exception ex)
            {
                //Assert                
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_usp_UC_X_Property_CurrentDatetime_ValidReturn()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.usp_UC_X_Property_CurrentDatetime(It.IsAny<long>())).Returns(new DateTime());
            //Act
            DateTime dt = _dashBoardBucketAwardManager.usp_UC_X_Property_CurrentDatetime(1);

            //Assert 
            Assert.AreEqual(DateTime.MinValue, dt);
        }

        /// <summary>
        /// Executes when Get Bucket Award Exculsion throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_VoidUploadedAwardBatch_Throws_Exception()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.VoidUploadedAwardBatch(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>())).Throws(new Exception("SQL Exception"));

            //Act        
            long batchId = 1000001;
            long bucketAwardID = 1000001;
            long UpdatedBy = 1000001;
            long userPropertyId = 1000001;
            bool isDapOverrideGranted = true;
                
            try
            {
               long result  = _dashBoardBucketAwardManager.VoidUploadedAwardBatch(batchId, bucketAwardID, UpdatedBy, userPropertyId, isDapOverrideGranted);
            }
            catch (Exception ex)
            {
                //Assert                
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_VoidUploadedAwardBatch_SaveSuccess()
        {
            //Arrange
            _dashboardBucketAwardDAL.Setup(x => x.VoidUploadedAwardBatch(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(1);

            //Act        
            long batchId = 1000001;
            long bucketAwardID = 1000001;
            long UpdatedBy = 1000001;
            long userPropertyId = 1000001;
            bool isDapOverrideGranted = true;
            long result = 0;
            
            result = _dashBoardBucketAwardManager.VoidUploadedAwardBatch(batchId, bucketAwardID, UpdatedBy, userPropertyId, isDapOverrideGranted);
            // Assert 
            Assert.AreEqual(1, result);

        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dashboardBucketAwardDAL = null;
            _dashBoardBucketAwardManager = null;
        }
        #endregion
    }
}

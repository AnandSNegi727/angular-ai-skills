using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Interfaces;
using Moq;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using System.Collections.Generic;
using ATI.Loyalty.WebApp.Entity.BulkApi;
using ATI.Loyalty.Common.Shared;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class GroupManagerTest
    {
        #region Constants
        /// <summary>
        /// The one
        /// </summary>
        private const long ONE = 1;
        /// <summary>
        /// The zero
        /// </summary>
        private const long ZERO = 0;
        /// <summary>
        /// The moq
        /// </summary>
        private const string MOQ = "Moq";
        /// <summary>
        /// The system exception
        /// </summary>
        private const string SYSTEM_EXCEPTION = "System.Exception";
        #endregion

        #region Private variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<IGroupDal> _dbop = null;

        /// <summary>
        /// The expiration rule test manager
        /// </summary>
        private GroupManager _groupManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dbop = new Mock<IGroupDal>();
            _groupManager = new GroupManager(_dbop.Object);
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dbop = null;
            _groupManager = null;
        }
        #endregion

        #region Test Methods
        /// <summary>
        /// Executes the insert group success.
        /// </summary>
        [TestMethod]
        public void Execute_InsertGroup_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertGroup(It.IsAny<GroupDetail>())).Returns(ONE);

            //Act
            long groupId = _groupManager.InsertGroup(new GroupDetail());

            //Assert
            Assert.AreEqual(ONE, groupId);
        }

        /// <summary>
        /// Executes the insert group error.
        /// </summary>
        [TestMethod]
        public void Execute_InsertGroup_Error()
        {
            //Arrange
            long groupId = ZERO;
            _dbop.Setup(fake => fake.InsertGroup(It.IsAny<GroupDetail>())).Throws(new Exception { });

            try
            {
                //Act
                groupId = _groupManager.InsertGroup(new GroupDetail());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, groupId);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the update group success.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateGroup_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.UpdateGroup(It.IsAny<GroupDetail>())).Returns(ONE);

            //Act
            long groupId = _groupManager.UpdateGroup(new GroupDetail());

            //Assert
            Assert.AreEqual(ONE, groupId);
        }

        /// <summary>
        /// Executes the update group error.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateGroup_Error()
        {
            //Arrange
            long groupId = ZERO;
            _dbop.Setup(fake => fake.UpdateGroup(It.IsAny<GroupDetail>())).Throws(new Exception { });

            try
            {
                //Act
                groupId = _groupManager.UpdateGroup(new GroupDetail());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, groupId);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get groups success.
        /// </summary>
        [TestMethod]
        public void Execute_GetGroups_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetGroups(It.IsAny<GroupDetail>())).Returns(new List<GroupDetail>() 
            { 
                new GroupDetail() 
                {
                    Id = ONE, 
                    Name = string.Empty,
                    CreatedBy = "User", 
                    CreatedDate = DateTime.Now, 
                    UpdatedBy = "User", 
                    UpdatedDate = DateTime.Now,
                    Active = true,
                    GroupDescription = "Group",
                    PlayerCount = 100,
                    GroupMultiplier = new GroupMultiplier()
                    {
                        ID = 1,
                        Active = true,
                        CreatedBy = "User",
                        CreatedDate = DateTime.Now,
                        UpdatesBy = "User",
                        UpdatedDate = DateTime.Now,
                        Description = "Group",
                        Basis = 1,
                        Factor = 1,
                        Name = "Group"
                    },
                    FromDate = DateTime.Now,
                    PropertyIds = "1",
                    GroupTypeId = 1, 
                    ToDate = DateTime.MaxValue
                } 
            });

            //Act
            List<GroupDetail> groupDetail = _groupManager.GetGroups(new GroupDetail());

            //Assert
            Assert.AreEqual(ONE, groupDetail.Count);
        }

        /// <summary>
        /// Executes the get groups error.
        /// </summary>
        [TestMethod]
        public void Execute_GetGroups_Error()
        {
            //Arrange
            List<GroupDetail> groupDetail = new List<GroupDetail>();
            _dbop.Setup(fake => fake.GetGroups(It.IsAny<GroupDetail>())).Throws(new Exception { });

            try
            {
                //Act
                groupDetail = _groupManager.GetGroups(new GroupDetail());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, groupDetail.Count);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the update group multiplier success.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateGroupMultiplier_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.UpdateGroupMultiplier(It.IsAny<GroupMultiplier>())).Returns(ONE);

            //Act
            long groupMultiplierId = _groupManager.UpdateGroupMultiplier(new GroupMultiplier());

            //Assert
            Assert.AreEqual(ONE, groupMultiplierId);
        }

        /// <summary>
        /// Executes the update group multiplier error.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateGroupMultiplier_Error()
        {
            //Arrange
            long groupMultiplierId = ZERO;
            _dbop.Setup(fake => fake.UpdateGroupMultiplier(It.IsAny<GroupMultiplier>())).Throws(new Exception { });

            try
            {
                //Act
                groupMultiplierId = _groupManager.UpdateGroupMultiplier(new GroupMultiplier());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, groupMultiplierId);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get player identifier success.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerId_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetPlayerId(It.IsAny<string>())).Returns(ONE);

            //Act
            long playerId = _groupManager.GetPlayerId(string.Empty);

            //Assert
            Assert.AreEqual(ONE, playerId);
        }

        /// <summary>
        /// Executes the get player identifier error.
        /// </summary>
        [TestMethod]
        public void Execute_GetPlayerId_Error()
        {
            //Arrange
            long playerId = ZERO;
            _dbop.Setup(fake => fake.GetPlayerId(It.IsAny<string>())).Throws(new Exception { });

            try
            {
                //Act
                playerId = _groupManager.GetPlayerId(string.Empty);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, playerId);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_InsertBulkReference_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertBulkReference(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<short>(), It.IsAny<int>())).Returns(true);

            //Act
            bool success = _groupManager.InsertBulkReference(new Guid(), 1, 1, 1);

            //Assert
            Assert.AreEqual(true, success);
        }

        [TestMethod]
        public void Execute_GetBulkOperationDetails_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetBulkOperationDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<BulkOperationResponse>() { new BulkOperationResponse() 
            { 
                BulkID = new Guid(),
                HttpMethod = "GET",
                HttpStatus = 200,
                OperationName = "Player Upload",
                Status = 200
            }});

            //Act
            IEnumerable<BulkOperationResponse> bulkOperationResponse = _groupManager.GetBulkOperationDetails(1, 1);

            //Assert
            Assert.IsNotNull(bulkOperationResponse);
        }

        [TestMethod]
        public void Execute_PlayerValid_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.usp_playerValid_sel(It.IsAny<long?>(), It.IsAny<string>())).Returns(new PlayerValid() { Archived = false, Dap = false, Deceased = false, Merged = false});

            //Act
            PlayerValid  playerValid = _groupManager.IsPlayerValid(1, "CX000000300");

            //Assert
            Assert.IsNotNull(playerValid);
            Assert.IsFalse(playerValid.Dap);
        }

        [TestMethod]
        public void Execute_GroupExists_Success()
        {
            //Arrange
            DataTable tbGroups = new DataTable("Groups");
            tbGroups.Columns.Add("Name");
            tbGroups.Rows.Add("Group A");
            DataSet dsGroups = new DataSet("Groups");
            dsGroups.Tables.Add(tbGroups);

            _dbop.Setup(fake => fake.IsGroupAlreadyExists(It.IsAny<string>(), It.IsAny<long>())).Returns(dsGroups);

            //Act
            DataSet groups = _groupManager.IsGroupAlreadyExists("Group A", 1);

            //Assert
            Assert.IsNotNull(groups);
            Assert.IsTrue(groups.Tables.Count > 0);
        }
        #endregion
    }
}

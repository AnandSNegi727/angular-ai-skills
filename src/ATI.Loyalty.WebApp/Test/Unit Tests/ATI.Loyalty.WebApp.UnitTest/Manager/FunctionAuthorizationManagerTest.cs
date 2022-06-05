using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ATI.Loyalty.Rewards.DAL.Interfaces;
using ATI.Loyalty.WebApp.Manager;
using ATI.Loyalty.Rewards.Data;
using System.Collections.Generic;
using ATI.Loyalty.WebApp.Entity;
using System.Data.SqlClient;
using System.Runtime.Serialization;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// Test class for FunctionAuthorizationManager.
    /// </summary>
    [TestClass]
    public class FunctionAuthorizationManagerTest
    {
        #region Private Variables
        private Mock<IOverrideDAL> _mockDal = null;
        private FunctionAuthorizationManager _manager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Test initialize.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _mockDal = new Mock<IOverrideDAL>();
            _manager = new FunctionAuthorizationManager(_mockDal.Object);
        }
        #endregion

        #region Test Clean Up
        /// <summary>
        /// Test clean up.
        /// </summary>
        [TestCleanup]
        public void TestCleanUp()
        {
            _manager = null;
            _mockDal = null;
        }
        #endregion

        #region Test Methods
        /// <summary>
        /// GetOverrideType success test.
        /// </summary>
        [TestMethod]
        public void GetOverrideType_Success()
        {
            //Arrage
            _mockDal.Setup(fake => fake.GetUC_X_OverrideTypeList(It.IsAny<long?>()))
                .Returns(new List<UC_X_OverrideType>() { new UC_X_OverrideType() { OverrideType = "IssueComp" } });

            //Act
            UC_X_OverrideType overrideType = _manager.GetOverrideType(OverRideType.IssueComp);

            //Assert
            Assert.AreEqual("IssueComp", overrideType.OverrideType);
        }

        /// <summary>
        /// GetOverrideType when dal throws SQL exception.
        /// </summary>
        [TestMethod]
        public void GetOverrideType_DALThrowsSQLException()
        {
            //Arrage
            var sqlException = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _mockDal.Setup(fake => fake.GetUC_X_OverrideTypeList(It.IsAny<long?>())).Throws(sqlException);

            try
            {
                //Act
                UC_X_OverrideType overrideType = _manager.GetOverrideType(OverRideType.IssueComp);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(typeof(SqlException), ex.GetType());
            }
        }

        /// <summary>
        /// GetOverrideType when dal returns null.
        /// </summary>
        [TestMethod]
        public void GetOverrideType_DALReturnsNull()
        {
            //Arrage
            List<UC_X_OverrideType> result = null;
            _mockDal.Setup(fake => fake.GetUC_X_OverrideTypeList(It.IsAny<long?>())).Returns(result);

            //Act
            UC_X_OverrideType overrideType = _manager.GetOverrideType(OverRideType.IssueComp);

            //Assert
            Assert.AreEqual(null, overrideType.OverrideType);
        }
        #endregion
    }
}

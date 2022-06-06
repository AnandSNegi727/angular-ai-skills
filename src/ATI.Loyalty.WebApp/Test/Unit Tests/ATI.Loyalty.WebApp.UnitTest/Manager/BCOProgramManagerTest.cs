using Ati.Buckets.Models.BO;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using ATI.Loyalty.Rewards.DAL;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class BCOProgramManagerTest
    {
        #region Private Variables
        private BCOProgramManager _bCOProgramManager;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _bCOProgramManager = new BCOProgramManager();
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _bCOProgramManager = null;
        }
        #endregion

        [TestMethod]
        public void Execute_GetProgramType_ValidData()
        {
            //Act
            var actual = _bCOProgramManager.GetProgramType(new Entity.BCOProgramType() { Active = true, BCOProgramId = 1, CreatedBy ="Test", Name = "Test" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            Assert.IsInstanceOfType(actual, typeof(List<Entity.BCOProgramType>));
        }

        [TestMethod]
        public void Execute_InsertProgramType_ValidData()
        {
            //Act
            var actual = _bCOProgramManager.InsertProgramType(new Entity.BCOProgramType() { Active = true, BCOProgramId = 1, CreatedBy = "Test", Name = "Test" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
            Assert.IsInstanceOfType(actual, typeof(long));
        }

        [TestMethod]
        public void Execute_UpdateProgramType_ValidData()
        {
            //Act
            var actual = _bCOProgramManager.UpdateProgramType(new Entity.BCOProgramType() { Active = true, BCOProgramId = 1, CreatedBy = "Test", Name = "Test" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
            Assert.IsInstanceOfType(actual, typeof(long));
        }
    }
}

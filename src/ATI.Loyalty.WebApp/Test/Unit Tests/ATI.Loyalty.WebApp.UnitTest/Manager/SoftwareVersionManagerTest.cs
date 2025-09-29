using BUSINESS.Interfaces;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class SoftwareVersionManagerTest
    {
        #region Local Constants
        /// <summary>
        /// The player id1
        /// </summary>
        private const string PlayerId1 = "S2000000001";
        #endregion

        #region Private Fields
        /// <summary>
        /// The corporate reward dal
        /// </summary>
        private static Mock<ISoftwareVersionDAL> softwareVersionDAL;
        private static SoftwareVersionManager softwareVersionManager;
        /// <summary>
        /// The target to test
        /// </summary>
        #endregion

        #region Initializers
        [ClassInitialize]
        public static void SoftwareVersionManagerTestInitializer(TestContext context)
        {
            softwareVersionDAL = new Mock<ISoftwareVersionDAL>();
            softwareVersionManager = new SoftwareVersionManager(softwareVersionDAL.Object);
        }
        #endregion
        
        [TestMethod]
        public void Test_GetSoftwareVersions_DataIsProcessed()
        {
            // Arrange
            softwareVersionDAL.Setup(x => x.GetSoftwareVersions()).Returns(new System.Data.DataSet());


            // Act and Assert
            DataSet ds = null;
            try
            {
                ds = softwareVersionManager.GetSoftwareVersions();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual(".Net SqlClient Data Provider", ex.Source);
            }
        }
    }
}

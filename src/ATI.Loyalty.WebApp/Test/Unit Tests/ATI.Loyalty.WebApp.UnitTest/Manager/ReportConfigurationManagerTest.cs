using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Interfaces;
using Moq;
using BUSINESS.Manager;
using System.Collections.Generic;
using Entity;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class ReportConfigurationManagerTest
    {

        #region Private variables
        /// <summary>
        /// The report configuration dal
        /// </summary>
        private Mock<IReportConfigurationDAL> _reportConfigurationDal = null;

        /// <summary>
        /// The report configuration manager
        /// </summary>
        private ReportConfigurationManager _reportConfigurationManager = null;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _reportConfigurationDal = new Mock<IReportConfigurationDAL>();
            _reportConfigurationManager = new ReportConfigurationManager(_reportConfigurationDal.Object);

        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _reportConfigurationDal = null;
            _reportConfigurationManager = null;
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get reports configuration details when method returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetReportsConfigurationDetails_When_Method_Returns_ValidData()
        {
            //Arrange
            _reportConfigurationDal.Setup(fake => fake.GetReportsConfigurationDetails(It.IsAny<long>())).Returns(new List<ReportConfiguration> { new ReportConfiguration { ReportID = 1, ReportName = "Test", ReportDescription = "Test" } });
            //Act
            List<ReportConfiguration> lstReportConfiguration = _reportConfigurationManager.GetReportsConfigurationDetails(0);
            //Assert
            Assert.AreEqual(1, lstReportConfiguration[0].ReportID);
            Assert.AreEqual("Test", lstReportConfiguration[0].ReportName);
            Assert.AreEqual("Test", lstReportConfiguration[0].ReportDescription);
        }

        /// <summary>
        /// Executes the get reports configuration details when method returns empty data.
        /// </summary>
        [TestMethod]
        public void Execute_GetReportsConfigurationDetails_When_Method_Returns_EmptyData()
        {
            //Arrange
            _reportConfigurationDal.Setup(fake => fake.GetReportsConfigurationDetails(It.IsAny<long>())).Returns(new List<ReportConfiguration> { new ReportConfiguration { } });
            //Act
            List<ReportConfiguration> lstReportConfiguration = _reportConfigurationManager.GetReportsConfigurationDetails(0);
            //Assert
            Assert.AreEqual(1, lstReportConfiguration.Count);
            Assert.AreEqual(null, lstReportConfiguration[0].ReportName);
            Assert.IsNotNull(lstReportConfiguration);
        }

        /// <summary>
        /// Executes the save report configurations details when method returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_SaveReportConfigurationsDetails_When_Method_Returns_ValidData()
        {
            //Arrange
            _reportConfigurationDal.Setup(fake => fake.SaveReportConfigurationsDetails(It.IsAny<DataTable>())).Returns(1);
            //Act
            long result = _reportConfigurationManager.SaveReportConfigurationsDetails(new DataTable());
            //Assert
            Assert.AreEqual(1, result);
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Executes the get report types when method returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetReportTypes_When_Method_Returns_ValidData()
        {
            //Arrange
            _reportConfigurationDal.Setup(fake => fake.GetReportTypes()).Returns(new DataSet { });
            //Act
            DataSet ds = _reportConfigurationManager.GetReportTypes();
            //Assert
            Assert.IsNotNull(ds);
        }

        /// <summary>
        /// Executes the get reports configuration details when method throws error.
        /// </summary>
        [TestMethod]
        public void Execute_GetReportsConfigurationDetails_When_Method_Throws_Error()
        {
            //Arrange
            _reportConfigurationDal.Setup(fake => fake.GetReportsConfigurationDetails(It.IsAny<long>())).Throws(new Exception { });
            List<ReportConfiguration> lstReportConfiguration = null;
            //Act
            try
            {
                lstReportConfiguration = _reportConfigurationManager.GetReportsConfigurationDetails(0);
            }
            //Assert
            catch (Exception ex)
            {
                Assert.AreEqual(null, lstReportConfiguration);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the save report configurations details when method throws error.
        /// </summary>
        [TestMethod]
        public void Execute_SaveReportConfigurationsDetails_When_Method_Throws_Error()
        {
            //Arrange
            _reportConfigurationDal.Setup(fake => fake.SaveReportConfigurationsDetails(It.IsAny<DataTable>())).Throws(new Exception { });
            //Act
            long result = 0;
            try
            {
                result = _reportConfigurationManager.SaveReportConfigurationsDetails(new DataTable());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, result);
                Assert.AreEqual("Moq", ex.Source);
            }
        }

        /// <summary>
        /// Executes the get report types when method throws error.
        /// </summary>
        [TestMethod]
        public void Execute_GetReportTypes_When_Method_Throws_Error()
        {
            //Arrange
            _reportConfigurationDal.Setup(fake => fake.GetReportTypes()).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _reportConfigurationManager.GetReportTypes();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
            }
        }
        #endregion
    }
}

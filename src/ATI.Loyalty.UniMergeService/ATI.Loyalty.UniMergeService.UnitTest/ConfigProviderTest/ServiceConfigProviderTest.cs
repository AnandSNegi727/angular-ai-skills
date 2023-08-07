using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Entities;
using ATI.Loyalty.Shared.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.ConfigProvider;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
namespace OasisLoyalty.UniMergeService.UnitTest.ConfigProviderTest
{
    [TestClass]
    public class ServiceConfigProviderTest
    {
        #region private constants
        private const string MOQ = "Moq";
        #endregion

        #region Private variables
        private Mock<IUniMergeServiceDAL> _uniMergeServiceDal = null;
        private Mock<ILogger> _logger = null;
        private ServiceConfigProvider _serviceConfigProvider = null;    
        #endregion

        #region Test Initialise

        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _uniMergeServiceDal = new Mock<IUniMergeServiceDAL>();
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_uniMergeServiceDal.Object);
            _logger = new Mock<ILogger>();
            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);         
            _serviceConfigProvider = new ServiceConfigProvider(_uniMergeServiceDal.Object, _logger.Object);
        }
        #endregion

        #region Test Method

        /// <summary>
        /// Executes the get service configuration when successful.
        /// </summary>
        [TestMethod]
        public void Execute_GetServiceConfig_When_Successful()
        {
            //Arrange
            _uniMergeServiceDal.Setup(x => x.GetServiceConfigValues(It.IsAny<string>())).Returns(new ServiceConfig());

            //Act
            ServiceConfig _serviceConfig = _serviceConfigProvider.GetServiceConfig(string.Empty);

            //Assert
            Assert.IsNotNull(_serviceConfig);
        }

        /// <summary>
        /// Executes the get service configuration when throws error.
        /// </summary>
        [TestMethod]
        public void Execute_GetServiceConfig_When_ThrowsError()
        {
            //Arrange
            ServiceConfig _serviceConfig = null;
            _uniMergeServiceDal.Setup(x => x.GetServiceConfigValues(It.IsAny<string>())).Throws(new Exception { Source = MOQ });

            //Act
            _serviceConfig = _serviceConfigProvider.GetServiceConfig(string.Empty);

            //Assert
            Assert.IsNotNull(_serviceConfig);

        }
        
        #endregion

        #region Test Cleanup

        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _uniMergeServiceDal = null;
            _logger = null;
        }
        #endregion

    }
}

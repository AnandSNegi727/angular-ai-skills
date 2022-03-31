using HA.Common.Container;
using HA.Common.Shared.Entities;
using HA.Common.Shared.Interfaces;
using Microsoft.Practices.EnterpriseLibrary.Logging;
using Microsoft.Practices.Unity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.Logger;
using OasisLoyalty.UniMergeService.Shared.Interfaces;
using System;
using static OasisLoyalty.UniMergeService.Shared.Enums.Enums;

namespace OasisLoyalty.UniMergeService.UnitTest.LoggerTest
{
    [TestClass]
    public class UniMergeServiceLoggerTest
    {
        #region Private Variables
        private Mock<IUniMergeServiceDAL> _unimergeServiceDAL = null;
        private UniMergeServiceLogger _unimergeServiceLogger = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _unimergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            Unity.CheckRegistered<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);

            _unimergeServiceLogger = new UniMergeServiceLogger();
        }
        #endregion

        #region Test Method
        /// <summary>
        /// Executes the error.
        /// </summary>
        [TestMethod]
        public void Execute_Error()
        {
            //Arrange
            _unimergeServiceDAL.Setup(x => x.LogToDatabase(It.IsAny<string>(), It.IsAny<MessageType>(), It.IsAny<long?>()));
            try
            {
                //Act
                _unimergeServiceLogger.Error(string.Empty, 1);
            }
            catch (Exception)
            {
                //Assert
                _unimergeServiceDAL.Verify(x => x.LogToDatabase(It.IsAny<string>(), It.IsAny<MessageType>(), It.IsAny<long?>()), Times.Never);
            }
        }
        #endregion

        #region Test Cleanup

        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _unimergeServiceDAL = null;
            _unimergeServiceLogger = null;
        }
        #endregion


    }
}

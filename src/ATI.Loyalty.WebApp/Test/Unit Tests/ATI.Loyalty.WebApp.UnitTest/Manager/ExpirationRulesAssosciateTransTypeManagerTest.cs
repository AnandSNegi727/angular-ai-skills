using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class ExpirationRulesAssosciateTransTypeManagerTest
    {
        #region Constants
        private const int ONE = 1;
        private const int ZERO = 0;
        private const string SQL_EXCEPTION = "SQL Exception";
        private const string EXCEPTION_SOURCE = "Moq";
        private const string EXCEPTION_TYPE = "System.Exception";
        #endregion

        #region Private Variables
        private Mock<IExpirationRulesAssociateTransTypeDAL> _expirationRulesAssociateTransTypeDAL = null;
        private ExpirationRulesAssosciateTransTypeManager _expirationRulesAssosciateTransTypeManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _expirationRulesAssociateTransTypeDAL = new Mock<IExpirationRulesAssociateTransTypeDAL>();
            _expirationRulesAssosciateTransTypeManager = new ExpirationRulesAssosciateTransTypeManager(_expirationRulesAssociateTransTypeDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _expirationRulesAssociateTransTypeDAL = null;
            _expirationRulesAssosciateTransTypeManager = null;
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Get All Transactions Without ExpRule success
        /// </summary>
        [TestMethod]
        public void GetAllTransactionsWithoutExpRule_Success()
        {
            //Arrange
            _expirationRulesAssociateTransTypeDAL.Setup(x => x.GetAllTransactionsWithoutExpRule(It.IsAny<long>())).Returns(new DataSet());

            //Act
            var actual = _expirationRulesAssosciateTransTypeManager.GetAllTransactionsWithoutExpRule(ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Tables.Count);
        }

        /// <summary>
        /// Update Exception Status rror
        /// </summary>
        [TestMethod]
        public void UpdateExceptionStatus_Error()
        {
            //Arrange
            _expirationRulesAssociateTransTypeDAL.Setup(x => x.GetAllTransactionsWithoutExpRule(It.IsAny<long>())).Throws(new Exception("SQL Exception"));

            //Act
            DataSet ds = null;
            try
            {
                ds = _expirationRulesAssosciateTransTypeManager.GetAllTransactionsWithoutExpRule(ONE);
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
    }
}

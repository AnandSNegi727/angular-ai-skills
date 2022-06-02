using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using System.Collections.Generic;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS;
using System.Data;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared.Entity;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class ExpirationRulesBucketManagerTest
    {
        #region Private variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<IExpirationRuleBucketDAL> _dbop = null;
        private Mock<IExpirationDAL> _dal = null;

        /// <summary>
        /// The expiration rule test manager
        /// </summary>
        private ExpirationRulesBucketManager _expirationRuleBucketManager = null;
        #endregion

        #region Constants
        /// <summary>
        /// The moq
        /// </summary>
        private const string MOQ = "Moq";
        /// <summary>
        /// The system exception
        /// </summary>
        private const string SYSTEM_EXCEPTION = "System.Exception";
        #endregion
        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dbop = new Mock<IExpirationRuleBucketDAL>();
            _dal = new Mock<IExpirationDAL>();
            _expirationRuleBucketManager = new ExpirationRulesBucketManager(_dbop.Object, _dal.Object);
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get promo transaction type success.
        /// </summary>
        [TestMethod]
        public void Execute_GetPromoTransactionType_Success()
        {
            //Arrange
            _dal.Setup(fake => fake.GetPromoDollarTransactionType()).Returns(new List<TransactionType>() { new TransactionType() { TransactionTypeID = 1 } });

            //Act
            List<TransactionType> transactionTypes = _expirationRuleBucketManager.GetPromoDollarTransactionType();

            //Assert
            Assert.AreEqual(1, transactionTypes.Count);
            Assert.AreNotEqual(null, transactionTypes);
        }

        /// <summary>
        /// Executes the get promo transaction type throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_GetPromoTransactionType_Throws_SystemException_Error()
        {
            //Arrange
            _dal.Setup(fake => fake.GetPromoDollarTransactionType()).Throws(new Exception { });

            List<TransactionType> transactionTypes = null;
            try
            {
                //Act
                transactionTypes = _expirationRuleBucketManager.GetPromoDollarTransactionType();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, transactionTypes);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the save expiration rule runs with no error.
        /// </summary>
        [TestMethod]
        public void Execute_SaveExpirationRule_Runs_With_NoError()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertExpirationRules(It.IsAny<ExpirationRuleInfo>())).Returns(1);
            //Act
            long expirationRule = _expirationRuleBucketManager.SaveExpirationRule(new ExpirationRule(), new List<ExpirationRuleTransactionTypeInfo>());
            //Assert
            _dbop.Verify(fake => fake.InsertExpirationRules(It.IsAny<ExpirationRuleInfo>()), Times.Once);
            Assert.AreEqual(1, expirationRule);

        }


        /// <summary>
        /// Executes the save expiration rule throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_SaveExpirationRule_Throws_SystemException_Error()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertExpirationRules(It.IsAny<ExpirationRuleInfo>())).Throws(new Exception { });
            try
            {
                //Act
                long expirationRule = _expirationRuleBucketManager.SaveExpirationRule(new ExpirationRule(), new List<ExpirationRuleTransactionTypeInfo>());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get promo dollar expiration rules success.
        /// </summary>
        [TestMethod]
        public void Execute_GetPromoDollarExpirationRules_Success()
        {
            //Arrange
            _dal.Setup(fake => fake.GetPromoDollarExpirationRules()).Returns(new List<ExpirationRuleInfo>() { new ExpirationRuleInfo() { ExpirationRuleID = 1 } });

            //Act
            List<ExpirationRuleInfo> expirationRule = _expirationRuleBucketManager.GetPromoDollarExpirationRules();

            //Assert
            Assert.AreEqual(1, expirationRule.Count);
            Assert.AreNotEqual(null, expirationRule);
        }

        /// <summary>
        /// Executes the get promo dollar expiration rules throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_GetPromoDollarExpirationRules_Throws_SystemException_Error()
        {
            //Arrange
            _dal.Setup(fake => fake.GetPromoDollarExpirationRules()).Throws(new Exception { });

            List<ExpirationRuleInfo> expirationRule = null;
            try
            {
                //Act
                expirationRule = _expirationRuleBucketManager.GetPromoDollarExpirationRules();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, expirationRule);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get expiration rules success.
        /// </summary>
        [TestMethod]
        public void Execute_GetExpirationRules_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetExpirationRules()).Returns(new DataSet());

            //Act
            DataSet expirationRule = _expirationRuleBucketManager.GetExpirationRules();

            //Assert
            Assert.AreEqual(0, expirationRule.Tables.Count);
            Assert.AreNotEqual(null, expirationRule);
        }


        /// <summary>
        /// Executes the get expiration rules throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_GetExpirationRules_Throws_SystemException_Error()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetExpirationRules()).Throws(new Exception { });

            DataSet expirationRule = null;
            try
            {
                //Act
                expirationRule = _expirationRuleBucketManager.GetExpirationRules();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, expirationRule);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get expiration method success.
        /// </summary>
        [TestMethod]
        public void Execute_GetExpirationMethod_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetExpirationMethod()).Returns(new DataSet());

            //Act
            DataSet expirationMethods = _expirationRuleBucketManager.GetExpirationMethod();

            //Assert
            Assert.AreEqual(0, expirationMethods.Tables.Count);
            Assert.AreNotEqual(null, expirationMethods);
        }

        /// <summary>
        /// Executes the get expiration method throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_GetExpirationMethod_Throws_SystemException_Error()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetExpirationMethod()).Throws(new Exception { });

            DataSet expirationMethods = null;
            try
            {
                //Act
                expirationMethods = _expirationRuleBucketManager.GetExpirationMethod();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, expirationMethods);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get specific expiration rules success.
        /// </summary>
        [TestMethod]
        public void Execute_GetSpecificExpirationRules_Success()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetSpecificExpirationRules(It.IsAny<long>())).Returns(new DataSet());

            //Act
            DataSet expirationRule = _expirationRuleBucketManager.GetSpecificExpirationRules(1);

            //Assert
            Assert.AreEqual(0, expirationRule.Tables.Count);
            Assert.AreNotEqual(null, expirationRule);
        }

        /// <summary>
        /// Executes the get specific expiration rules throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_GetSpecificExpirationRules_Throws_SystemException_Error()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetSpecificExpirationRules(It.IsAny<long>())).Throws(new Exception { });

            DataSet expirationRule = null;
            try
            {
                //Act
                expirationRule = _expirationRuleBucketManager.GetSpecificExpirationRules(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, expirationRule);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get transaction types success.
        /// </summary>
        [TestMethod]
        public void Execute_GetTransactionTypes_Success()
        {
            //Arrange
            Mock<IDataReader> mockDataReader = new Mock<IDataReader>();
            bool success = true;
            mockDataReader.Setup(x => x.Read())
                          .Returns(() => success).Callback(() => success = false);
            _dbop.Setup(fake => fake.GetExpirationRuleTransactionTypes(It.IsAny<long>())).Returns(mockDataReader.Object);

            //Act
            List<ExpirationRuleTransactionTypeInfo> transactionTypes = _expirationRuleBucketManager.GetExpirationRuleTransactionTypes(1);

            //Assert
            Assert.AreEqual(1, transactionTypes.Count);
        }

        /// <summary>
        /// Executes the get transaction types throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_GetTransactionTypes_Throws_SystemException_Error()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetExpirationRuleTransactionTypes(It.IsAny<long>())).Throws(new Exception { });
            List<ExpirationRuleTransactionTypeInfo> transactionTypes = null;
            try
            {
                //Act
                transactionTypes = _expirationRuleBucketManager.GetExpirationRuleTransactionTypes(1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, transactionTypes);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        
        [TestMethod]
        public void Execute_GetPromoExpirationDate_Success()
        {
            //Arrange
            DateTime today = DateTime.Now;
            ExpirationRuleInfo expirationRule = new ExpirationRuleInfo() { ExpirationDate = today };
            _dal.Setup(fake => fake.GetPromoExpirationDate(It.IsAny<DateTime>(), It.IsAny<long>(), It.IsAny<string>())).Returns(expirationRule);

            //Act
            ExpirationRuleInfo rule = _expirationRuleBucketManager.GetPromoExpirationDate(DateTime.Now,1, "Adjustment");

            //Assert
            Assert.AreEqual(today, rule.ExpirationDate);
        }

        [TestMethod]
        public void Execute_GetPromoExpirationDate_Error()
        {
            //Arrange
            ExpirationRuleInfo expirationDate = null;
            _dal.Setup(fake => fake.GetPromoExpirationDate(It.IsAny<DateTime>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception { });

            //Act
            try
            {
                //Act
                expirationDate = _expirationRuleBucketManager.GetPromoExpirationDate(DateTime.Now, 1, "Adjustment");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, expirationDate);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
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
            _dbop = null;
            _expirationRuleBucketManager = null;
        }
        #endregion
    }
}

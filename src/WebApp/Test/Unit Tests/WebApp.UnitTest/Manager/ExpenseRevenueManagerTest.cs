using System;
using System.Collections.Generic;
using ATI.Oasis.Loyalty.Common.Data.Interface;
using ATI.Oasis.Loyalty.Common.Shared.Entity;
using BUSINESS.DAL.Interface;
using BUSINESS.Manager;
using HA.HALo.Common.Business.System.Configuration;
using HA.HALo.Common.Shared.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class ExpenseRevenueManagerTest
    {
        #region Variable Declaration
        Mock<IExpenseRevenueDAL> _expenseDal;
        ExpenseRevenueManager _manager;
        Mock<IProfitabilityDAL> _profitabilityDAL;
        #endregion

        #region Constants
        private const string EXPENSE_NAME = "Expense";
        private const string EXCEPTION_NAME = "System.Exception";
        private const string SOURCE = "Moq";
        private const long IDENTITY_ONE = 1;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _expenseDal = new Mock<IExpenseRevenueDAL>();
            _profitabilityDAL = new Mock<IProfitabilityDAL>();
            _manager = new ExpenseRevenueManager(_expenseDal.Object, _profitabilityDAL.Object);
        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _expenseDal = null;
            _manager = null;
        }
        #endregion

        #region Unit Tests
        /// <summary>
        /// Gets the expense revenue list success.
        /// </summary>
        [TestMethod]
        public void GetExpenseRevenueList_Success()
        {
            //Arrange
            var expenses = new List<ExpenseRevenue>(){ new ExpenseRevenue() { ID = 1, Active = true, Name = EXPENSE_NAME } };
            _expenseDal.Setup(fake => fake.GetProfitabilityConfigurationData()).Returns(new ProfitabilityConfigurationData() { DataPoints = expenses });

            //Act
            var data = _manager.GetProfitabilityConfigurationData();
            expenses = data.DataPoints;

            //Assert
            Assert.AreNotEqual(null, expenses);
            Assert.AreEqual(IDENTITY_ONE, expenses.Count);
            Assert.AreEqual(EXPENSE_NAME, expenses[0].Name);
        }

        /// <summary>
        /// Gets the restriction throws system exception.
        /// </summary>
        [TestMethod]
        public void GetRestriction_Throws_SystemException()
        {
            //Arrange
            _expenseDal.Setup(fake => fake.GetProfitabilityConfigurationData()).Throws(new Exception { });

            List<ExpenseRevenue> expenses = null;
            try
            {
                //Act
                var data = _manager.GetProfitabilityConfigurationData();
                expenses = data?.DataPoints;
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, expenses);
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Updates the configurations success.
        /// </summary>
        [TestMethod]
        public void UpdateProfitabilityConfiguration_Success()
        {
            //Arrange
            _profitabilityDAL.Setup(fake => fake.UpdateProfitabilityConfiguration(It.IsAny<ProfitabilityConfigurationData>())).Returns(true);

            //Act
            bool success = _manager.UpdateProfitabilityConfiguration(new ProfitabilityConfigurationData());

            //Assert
            Assert.AreEqual(true, success);
        }

        /// <summary>
        /// Updates the configurations throws system exception.
        /// </summary>
        [TestMethod]
        public void UpdateProfitabilityConfiguration_Throws_SystemException()
        {
            //Arrange
            _profitabilityDAL.Setup(fake => fake.UpdateProfitabilityConfiguration(It.IsAny<ProfitabilityConfigurationData>())).Throws(new Exception { });

            try
            {
                //Act
                _manager.UpdateProfitabilityConfiguration(new ProfitabilityConfigurationData());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }
        #endregion

    }
}

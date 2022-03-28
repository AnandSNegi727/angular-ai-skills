using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Manager;
using BUSINESS.Interfaces;
using Moq;
using System.Data;
using System.Collections.Generic;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class TierConfigManagerTest
    {
        #region Constants
        /// <summary>
        /// The one
        /// </summary>
        private const long ONE = 1;
        /// <summary>
        /// The two
        /// </summary>
        private const int TWO = 2;
        /// <summary>
        /// The moq
        /// </summary>
        private const string MOQ = "Moq";
        /// <summary>
        /// The system exception
        /// </summary>
        private const string SYSTEM_EXCEPTION = "System.Exception";
        #endregion

        #region Private Variables
        private Mock<ITierConfigDAL> _tierConfigManagerDAL = null;
        private TierConfigManager _tierConfigManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _tierConfigManagerDAL = new Mock<ITierConfigDAL>();
            _tierConfigManager = new TierConfigManager(_tierConfigManagerDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _tierConfigManagerDAL = null;
            _tierConfigManager = null;
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the get all uc x tier when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllUC_X_Tier_When_Valid_Data()
        {
            //Arrange
            DataSet ds = new DataSet();
            DataTable dt = new DataTable("Table 1");
            ds.Tables.Add(dt);
            _tierConfigManagerDAL.Setup(x => x.GetAllUC_X_Tiers()).Returns(ds);

            //Act
            ds = _tierConfigManager.GetAllUC_X_Tiers();

            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(1, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the get all uc x tier throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetAllUC_X_Tier_Throws_Exception()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(x => x.GetAllUC_X_Tiers()).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _tierConfigManager.GetAllUC_X_Tiers();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the delete tier configuration success.
        /// </summary>
        [TestMethod]
        public void Execute_DeleteTierConfig_Success()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(x => x.DeleteTierConfig(It.IsAny<long>())).Returns(1);

            //Act
            int actual = 0;
            actual = _tierConfigManager.DeleteTierSliceDetails(ONE);

            //Assert
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the delete tier configuration throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_DeleteTierConfig_ThrowsException()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(x => x.DeleteTierConfig(It.IsAny<long>())).Throws(new Exception { });

            //Act
            int actual = 0;
            try
            {
                actual = _tierConfigManager.DeleteTierSliceDetails(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, actual);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the update slice status success.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateSliceStatus_Success()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(x => x.UpdateConfig(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(1);

            //Act
            int actual = 0;
            actual = _tierConfigManager.UpdateSliceStatus(ONE, string.Empty, ONE, true, true, true, true, TWO, true, string.Empty, string.Empty, string.Empty, string.Empty, true, true);

            //Assert
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Executes the update slice status throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_UpdateSliceStatus_ThrowsException()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(x => x.UpdateConfig(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Throws(new Exception { });

            //Act
            int actual = 0;
            try
            {
                actual = _tierConfigManager.UpdateSliceStatus(ONE, string.Empty, ONE, true, true, true, true, TWO, true, string.Empty, string.Empty, string.Empty, string.Empty, true, true);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, actual);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get tier configuration slice details when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetTierConfigSliceDetails_When_Valid_Data()
        {
            //Arrange
            DataSet ds = new DataSet();
            DataTable dt = new DataTable("Table 1");
            ds.Tables.Add(dt);
            _tierConfigManagerDAL.Setup(x => x.GetTierConfigSliceDetails()).Returns(ds);

            //Act
            ds = _tierConfigManager.GetTierConfigSliceDetals();

            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(1, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the get tier configuration slice details throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_GetTierConfigSliceDetails_ThrowsException()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(x => x.GetTierConfigSliceDetails()).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _tierConfigManager.GetTierConfigSliceDetals();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the get tier configuration slice off detals when valid data.
        /// </summary>
        [TestMethod]
        public void Execute_GetTierConfigSliceOffDetals_When_Valid_Data()
        {
            //Arrange
            DataSet ds = new DataSet();
            DataTable dt = new DataTable("Table 1");
            ds.Tables.Add(dt);
            _tierConfigManagerDAL.Setup(x => x.GetTierConfigSliceOffDetails()).Returns(ds);

            //Act
            ds = _tierConfigManager.GetTierConfigSliceOffDetals();

            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(1, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_GetTierConfigSliceOffDetals_ThrowsException()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(x => x.GetTierConfigSliceOffDetails()).Throws(new Exception { });

            //Act
            DataSet ds = null;
            try
            {
                ds = _tierConfigManager.GetTierConfigSliceOffDetals();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, ds);
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the tier bonuses success.
        /// </summary>
        [TestMethod]
        public void GetTierBonuses_Success()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(fake => fake.GetTierBonuses(It.IsAny<long>())).Returns(new DataSet());

            //Act
            DataSet tierBonuses = _tierConfigManager.GetTierBonuses(default(long));

            //Assert
            Assert.IsNotNull(tierBonuses);
        }

        /// <summary>
        /// Gets the tier bonuses throws system exception.
        /// </summary>
        [TestMethod]
        public void GetTierBonuses_Throws_SystemException()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(fake => fake.GetTierBonuses(It.IsAny<long>())).Throws(new Exception { });

            try
            {
                //Act
                _tierConfigManager.GetTierBonuses(default(long));
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(SYSTEM_EXCEPTION, ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void InsertTierSliceDetails_Success()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(x => x.insertTierConfig(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Verifiable();

            //Act
            _tierConfigManager.InsertTierSliceDetails(ONE, string.Empty, ONE, true, true, true, true, TWO, true, string.Empty, string.Empty, string.Empty, string.Empty, true, true);
        }

        [TestMethod]
        public void InsertTierSliceDetails_ThrowsException()
        {
            //Arrange
            _tierConfigManagerDAL.Setup(x => x.insertTierConfig(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Throws(new Exception("SQL Exception"));
            try
            {
                //Act
                _tierConfigManager.InsertTierSliceDetails(ONE, string.Empty, ONE, true, true, true, true, TWO, true, string.Empty, string.Empty, string.Empty, string.Empty, true, true);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void AddTierBonus_Success()
        {
            ////Arrange
            //_tierConfigManagerDAL.Setup(x => x.SaveTierBonusData(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<decimal?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<char>())).Returns(true);

            ////Act
            //bool success = _tierConfigManager.AddTierBonus(default(long), default(long), default(decimal), default(string), default(int));

            ////Assert
            //Assert.IsTrue(success);
        }

        [TestMethod]
        public void AddTierBonus_Error()
        {
            ////Arrange
            //_tierConfigManagerDAL.Setup(x => x.SaveTierBonusData(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<decimal?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<char>())).Returns(false);

            ////Act
            //bool success = _tierConfigManager.AddTierBonus(default(long), default(long), default(decimal), default(string), default(int));

            //Assert
            //Assert.IsFalse(success);
        }

        [TestMethod]
        public void AddTierBonus_ThrowsException()
        {
            //Arrange
            //_tierConfigManagerDAL.Setup(x => x.SaveTierBonusData(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<decimal?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<char>())).Throws(new Exception("SQL Exception"));

            //// Act
            //try
            //{
            //    _tierConfigManager.AddTierBonus(default(long), default(long), default(decimal), default(string), default(int));
            //}
            //catch (Exception ex)
            //{
            //    //Assert
            //    Assert.AreEqual("Moq", ex.Source);
            //    Assert.AreEqual("System.Exception", ex.GetType().ToString());
            //}
        }

        [TestMethod]
        public void UpdateTierBonusData_Success()
        {
            //Arrange
            //_tierConfigManagerDAL.Setup(x => x.SaveTierBonusData(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<decimal?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<char>())).Returns(true);

            ////Act
            //bool success = _tierConfigManager.UpdateTierBonusData(default(int), default(decimal), default(string), default(int));

            ////Assert
            //Assert.IsTrue(success);
        }

        [TestMethod]
        public void UpdateTierBonusData_Error()
        {
            //Arrange
            //_tierConfigManagerDAL.Setup(x => x.SaveTierBonusData(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<decimal?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<char>())).Returns(false);

            ////Act
            //bool success = _tierConfigManager.UpdateTierBonusData(default(int), default(decimal), default(string), default(int));

            ////Assert
            //Assert.IsFalse(success);
        }

        [TestMethod]
        public void UpdateTierBonusData_ThrowsException()
        {
            //Arrange
            //_tierConfigManagerDAL.Setup(x => x.SaveTierBonusData(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<decimal?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<char>())).Throws(new Exception("SQL Exception"));

            //// Act
            //try
            //{
            //    _tierConfigManager.UpdateTierBonusData(default(int), default(decimal), default(string), default(int));
            //}
            //catch (Exception ex)
            //{
            //    //Assert
            //    Assert.AreEqual("Moq", ex.Source);
            //    Assert.AreEqual("System.Exception", ex.GetType().ToString());
            //}
        }
        #endregion
    }
}

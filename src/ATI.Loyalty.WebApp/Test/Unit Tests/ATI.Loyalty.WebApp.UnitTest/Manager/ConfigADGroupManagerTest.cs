using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class ConfigADGroupManagerTest
    {
        #region Private Variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<IConfigADGroupDAL> _dbop = null;
        /// <summary>
        /// The configuration ad group manager
        /// </summary>
        private ConfigADGroupManager _configADGroupManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _configADGroupManager = new ConfigADGroupManager();
            _dbop = new Mock<IConfigADGroupDAL>();
        }

        #endregion

        #region Test Methods
        /// <summary>
        /// Executes the when get ad group list returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetADGroupLIst_Returns_ValidData()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetADGroupList(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<ADGroup> { new ADGroup { Name = "Test", ID = 1, Active = true, CompDollarGuestLimit = 10, CompDollarGuestLimitOverride = true, CompDollarLimit = 10, CompDollarLimitOverride = false, CompDollarNegativeLimit = 10, CompDollarNegativeLimitOverride = false, CompDollarUserLimit = 10, CompDollarUserLimitOverride = false, AdGroupCompLimitXrefID = 1, CompOutlets = new List<OutletInfo>() { new OutletInfo() { ADGroupID = 1, OutletID = 1, OutletName = "Infog"} }, CreatedBy = "User", CreatedDate = DateTime.Now, UpdatedBy = "User", UpdatedDate = DateTime.Now, Global = true } });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            List<ADGroup> result = _configADGroupManager.GetADGroupList(0, string.Empty);
            //Assert   

            Assert.AreEqual("Test", result[0].Name.ToString());
            Assert.AreEqual(true, result[0].Active);
            Assert.AreEqual(1, result[0].ID);
        }

        /// <summary>
        /// Executes the when get ad group list returns empty data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetADGroupLIst_Returns_EmptyData()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetADGroupList(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<ADGroup> { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            List<ADGroup> result = _configADGroupManager.GetADGroupList(0, string.Empty);

            //Assert   
            Assert.AreEqual(0, result.Count);

        }

        /// <summary>
        /// Executes the when get ad group list returns error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetADGroupLIst_Throws_SystemException_Error()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetADGroupList(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            List<ADGroup> result = null;
            try
            {
                result = _configADGroupManager.GetADGroupList(0, string.Empty);
            }

            catch (Exception ex)
            {
                //Assert   
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }

        }

        /// <summary>
        /// Executes the when save ad group saves data perfectly with ad group identifier not minus one.
        /// </summary>
        [TestMethod]
        public void Execute_When_SaveADGroup_SavesDataPerfectly_WithAdGroupID_Not_MinusOne()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertADGroup(It.IsAny<string>(), It.IsAny<bool>())).Returns(1);
            _dbop.Setup(fake => fake.UpdateADGroup(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(2);
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            long result = _configADGroupManager.SaveADGroup(1, string.Empty, true);
            //Assert
            Assert.AreEqual(2, result);
        }

        /// <summary>
        /// Executes the when save ad group returns error on saving data with ad group identifier not minus one.
        /// </summary>
        [TestMethod]
        public void Execute_When_SaveADGroup_Throws_SystemException_OnSavingData_WithAdGroupID_Not_MinusOne()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertADGroup(It.IsAny<string>(), It.IsAny<bool>())).Returns(1);
            _dbop.Setup(fake => fake.UpdateADGroup(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Throws(new Exception { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            long result = 0;
            try
            {
                result = _configADGroupManager.SaveADGroup(1, string.Empty, true);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }

        }

        /// <summary>
        /// Executes the when save ad group saves data perfectly with ad group identifier minus one.
        /// </summary>
        [TestMethod]
        public void Execute_When_SaveADGroup_SavesDataPerfectly_WithAdGroupID_MinusOne()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertADGroup(It.IsAny<string>(), It.IsAny<bool>())).Returns(1);
            _dbop.Setup(fake => fake.UpdateADGroup(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(2);
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            long result = _configADGroupManager.SaveADGroup(-1, string.Empty, true);
            //Assert
            Assert.AreEqual(1, result);
        }


        /// <summary>
        /// Executes the when save ad group returns error on saving data with ad group identifier minus one.
        /// </summary>
        [TestMethod]
        public void Execute_When_SaveADGroup_Throws_SystemException_OnSavingData_WithAdGroupID_MinusOne()
        {
            //Arrange
            _dbop.Setup(fake => fake.InsertADGroup(It.IsAny<string>(), It.IsAny<bool>())).Throws(new Exception { });
            _dbop.Setup(fake => fake.UpdateADGroup(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(1);
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            long result = 0;
            try
            {
                result = _configADGroupManager.SaveADGroup(1, string.Empty, true);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when delete ad group deleted ad group.
        /// </summary>
        [TestMethod]
        public void Execute_When_DeleteADGroup_DeletedAdGroup()
        {
            //Arrange
            _dbop.Setup(fake => fake.DeleteADGroup(It.IsAny<long>())).Returns(1);
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            int result = _configADGroupManager.DeleteADGroup(0);

            //Assert
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Executes the when delete ad group returns error on deleting ad group.
        /// </summary>
        [TestMethod]
        public void Execute_When_DeleteADGroup_Throws_SystemException_OnDeletingAdGroup()
        {
            //Arrange
            _dbop.Setup(fake => fake.DeleteADGroup(It.IsAny<long>())).Throws(new Exception { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            int result = 0;
            try
            {
                result = _configADGroupManager.DeleteADGroup(0);
            }

            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(0, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when get ad group property l ist returns valid data.
        /// </summary>
        public void Execute_When_GetADGroupPropertyLIst_Returns_ValidData()
        {

            //Arrange
            _dbop.Setup(fake => fake.GetADGroupPropertyList(It.IsAny<long>())).Returns(new List<ADGroupProperty> { new ADGroupProperty { PropertyName = "Test", ID = 1, DefaultFlag = true } });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            List<ADGroupProperty> result = _configADGroupManager.GetADGroupPropertyList(0);
            //Assert   

            Assert.AreEqual("Test", result[0].PropertyName.ToString());
            Assert.AreEqual(true, result[0].DefaultFlag);
            Assert.AreEqual(1, result[0].ID);
        }

        /// <summary>
        /// Executes the when get ad group property l ist returns empty data.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetADGroupPropertyLIst_Returns_EmptyData()
        {

            //Arrange
            _dbop.Setup(fake => fake.GetADGroupPropertyList(It.IsAny<long>())).Returns(new List<ADGroupProperty> { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            List<ADGroupProperty> result = _configADGroupManager.GetADGroupPropertyList(0);
            //Assert   

            Assert.AreEqual(0, result.Count);

        }

        /// <summary>
        /// Executes the when get ad group property l ist returns error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetADGroupPropertyLIst_Throws_SystemException_Error()
        {
            //Arrange
            _dbop.Setup(fake => fake.GetADGroupPropertyList(It.IsAny<long>())).Throws(new Exception { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            List<ADGroupProperty> result = null;
            try
            {
                result = _configADGroupManager.GetADGroupPropertyList(0);
            }

            catch (Exception ex)
            {
                //Assert   
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when save ad group property list saves data perfectly.
        /// </summary>
        [TestMethod]
        public void Execute_When_SaveADGroupPropertyList_SavesDataPerfectly()
        {
            //Arrange 
            var tupletoReturn = Tuple.Create<long, string>(1,"Test");
            _dbop.Setup(fake => fake.SaveADGroupPropertyList(It.IsAny<DataTable>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(tupletoReturn);
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);
            //Act
            long result =-1;
            result = _configADGroupManager.SaveADGroupPropertyList(new DataTable(),false, string.Empty,false,false).Item1;
            //Assert
            Assert.IsTrue (result>-1);
        }


        /// <summary>
        /// Executes the when save ad group property list returns error on saving data.
        /// </summary>
        [TestMethod]
        public void Execute_When_SaveADGroupPropertyList_Throws_SystemException_OnSavingData()
        {

            //Arrange 
            _dbop.Setup(fake => fake.SaveADGroupPropertyList(It.IsAny<DataTable>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Throws(new Exception { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);
            //Act
            long result = -1;
            try
            {
                result = _configADGroupManager.SaveADGroupPropertyList(new DataTable(), false, string.Empty, false,false).Item1;
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }

        }

        /// <summary>
        /// Executes the when get all active properties returns valid dataset.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetAllActiveProperties_Returns_ValidDataset()
        {
            //Arrange 
            _dbop.Setup(fake => fake.GetAllActiveProperties()).Returns(new DataSet { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);
            //Act

            DataSet ds = null;
            ds = _configADGroupManager.GetAllActiveProperties();
            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get all active properties returns error.
        /// </summary>
        [TestMethod]
        public void Execute_When_GetAllActiveProperties_Throws_SystemException_Error()
        {
            //Arrange 
            _dbop.Setup(fake => fake.GetAllActiveProperties()).Throws(new Exception { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);
            //Act
            DataSet ds = null;
            try
            {
                ds = _configADGroupManager.GetAllActiveProperties();
            }

            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_When_GetPropertyListByADGroups_ValidDataSet()
		{
            //Arrange 
            _dbop.Setup(fake => fake.GetPropertyListByADGroups( It.IsAny<string>() , It.IsAny<string>())).Returns(It.IsAny<DataSet>());
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            DataSet ds = _configADGroupManager.GetPropertyListByADGroups(string.Empty, string.Empty);            
            
            //Assert
            Assert.IsNull(ds);           
           
        }

        [TestMethod]
        public void Execute_When_GetPropertyListByADGroups_Throws_SystemException_Error()
        {
            //Arrange 
            _dbop.Setup(fake => fake.GetPropertyListByADGroups(It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);

            //Act
            DataSet ds = null;
            try
            {
                ds = _configADGroupManager.GetPropertyListByADGroups(string.Empty, string.Empty);
            }

            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }


        [TestMethod]
        public void Execute_When_SaveCompLimits_Throws_SystemException_OnSavingData()
        {
            //Arrange 
            _dbop.Setup(fake => fake.SaveCompLimits(It.IsAny<ADGroup>())).Throws(new Exception { });
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);
            //Act
            bool result = false;
            try
            {
                result = _configADGroupManager.SaveCompLimits(new ADGroup());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }

        }

        [TestMethod]
        public void Execute_When_SaveCompLimits_SavesDataPerfectly()
        {
            //Arrange 
            _dbop.Setup(fake => fake.SaveCompLimits(It.IsAny<ADGroup>())).Returns(It.IsAny<bool>());
            _configADGroupManager = new ConfigADGroupManager(_dbop.Object);
            //Act
            bool result = false;
            ADGroup aDGroup = new ADGroup();
            aDGroup.Name = "Test1";
            aDGroup.ID = 100001;
            aDGroup.Active = true;
            aDGroup.AdGroupCompLimitXrefID = 100000001;
            
            result = _configADGroupManager.SaveCompLimits(aDGroup);
            
            //Assert
            Assert.AreEqual(false, result);
                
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
            _configADGroupManager = null;
        }
        #endregion
    }
}

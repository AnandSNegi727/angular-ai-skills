using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.BUSINESS;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// Summary description for EditMenuManagerTest
    /// </summary>
    [TestClass]
    public class EditMenuManagerTest
    {
        #region Private Variables
        /// <summary>
        /// The dbop
        /// </summary>
        private Mock<IEditMenuDAL> _editMenuDAL = null;
        /// <summary>
        /// The configuration ad group manager
        /// </summary>
        private EditMenuManager _editMenuManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _editMenuDAL = new Mock<IEditMenuDAL>();
            _editMenuManager = new EditMenuManager(_editMenuDAL.Object);
        }

        #endregion

        #region Test Methods
        /// <summary>
        /// Executes the when get zero level menu items returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_getZeroLevelMenuItems_Returns_ValidData()
        {
            //Arrange
            _editMenuDAL.Setup(fake => fake.getZeroLevelMenuItems()).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _editMenuManager.getZeroLevelMenuItems();
            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get zero level menu items throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_getZeroLevelMenuItems_Throws_SystemException_Error()
        {
            //Arrange 
            _editMenuDAL.Setup(fake => fake.getZeroLevelMenuItems()).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _editMenuManager.getZeroLevelMenuItems();
            }

            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when get first level menu items returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_getFirstLevelMenuItems_Returns_ValidData()
        {
            //Arrange
            _editMenuDAL.Setup(fake => fake.getFirstLevelMenuItems()).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _editMenuManager.getFirstLevelMenuItems();
            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get first level menu items throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_getFirstLevelMenuItems_Throws_SystemException_Error()
        {
            //Arrange 
            _editMenuDAL.Setup(fake => fake.getFirstLevelMenuItems()).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _editMenuManager.getFirstLevelMenuItems();
            }

            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when get second level menu items returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_getSecondLevelMenuItems_Returns_ValidData()
        {
            //Arrange
            _editMenuDAL.Setup(fake => fake.getSecondLevelMenuItems()).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _editMenuManager.getSecondLevelMenuItems();
            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get seond level menu items throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_getSeondLevelMenuItems_Throws_SystemException_Error()
        {
            //Arrange 
            _editMenuDAL.Setup(fake => fake.getSecondLevelMenuItems()).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _editMenuManager.getSecondLevelMenuItems();
            }

            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
        /// <summary>
        /// Executes the when get function list returns valid data.
        /// </summary>
        [TestMethod]
        public void Execute_When_getFunctionList_Returns_ValidData()
        {
            //Arrange
            _editMenuDAL.Setup(fake => fake.getFunctionList()).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _editMenuManager.getFunctionList();
            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }

        /// <summary>
        /// Executes the when get function list throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_getFunctionList_Throws_SystemException_Error()
        {
            //Arrange 
            _editMenuDAL.Setup(fake => fake.getFunctionList()).Throws(new Exception { });
            //Act
            DataSet ds = null;
            try
            {
                ds = _editMenuManager.getFunctionList();
            }

            catch (Exception ex)
            {
                Assert.AreEqual(null, ds);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when addmenu item returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_AddmenuItem_Returns_true()
        {

            //Arrange
            _editMenuDAL.Setup(fake => fake.AddMenuItem(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(true);

            //Act
            bool result = false;
            result = _editMenuManager.AddMenuItem(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, false, string.Empty, null);
            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when addmenu item throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_AddmenuItem_Throws_SystemException_Error()
        {

            //Arrange 
            _editMenuDAL.Setup(fake => fake.AddMenuItem(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<long?>())).Throws(new Exception { });
            //Act
            bool result = false;
            try
            {
                result = _editMenuManager.AddMenuItem(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, false, string.Empty,null);
            }

            catch (Exception ex)
            {
                Assert.AreEqual(false, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Executes the when editmenu item returns true.
        /// </summary>
        [TestMethod]
        public void Execute_When_EditmenuItem_Returns_true()
        {

            //Arrange
            _editMenuDAL.Setup(fake => fake.EditMenuItem(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(true);

            //Act
            bool result = false;
            result = _editMenuManager.EditMenuItem(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, false, string.Empty, string.Empty, string.Empty, string.Empty, null);
            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the when editmenu item throws system exception error.
        /// </summary>
        [TestMethod]
        public void Execute_When_EditmenuItem_Throws_SystemException_Error()
        {

            //Arrange 
            _editMenuDAL.Setup(fake => fake.EditMenuItem(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>())).Throws(new Exception { });
            //Act
            bool result = false;
            try
            {
                result = _editMenuManager.EditMenuItem(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, false, string.Empty, string.Empty, string.Empty, string.Empty, null);
            }

            catch (Exception ex)
            {
                Assert.AreEqual(false, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }

        [TestMethod]
        public void Execute_When_getCustomContentList_Returns_ValidData()
        {
            //Arrange
            _editMenuDAL.Setup(fake => fake.getCustomContentList()).Returns(new DataSet { });

            //Act
            DataSet ds = null;
            ds = _editMenuManager.getCustomContentList();
            //Assert
            Assert.AreEqual(0, ds.Tables.Count);
        }



        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _editMenuDAL = null;
            _editMenuManager = null;
        }
        #endregion
    }
}

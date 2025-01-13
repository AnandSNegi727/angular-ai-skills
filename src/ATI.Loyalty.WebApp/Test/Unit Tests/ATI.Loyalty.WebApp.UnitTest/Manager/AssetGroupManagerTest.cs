using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using System.Data.SqlClient;
using BUSINESS.Manager;
using System.Collections.Generic;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class AssetGroupManagerTest
    {
        #region Private Variables
        private AssetGroupManager _assetGroupManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _assetGroupManager = new AssetGroupManager();
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _assetGroupManager = null;
        }
        #endregion

        [TestMethod]
        public void Execute_GetProperty_ValidData()
        {
            //Act
            var actual = _assetGroupManager.GetProperty();

            //Assert
            Assert.IsNotNull(actual);
            //Assert.AreNotEqual(0, actual.Count);
            Assert.IsInstanceOfType(actual, typeof(List<Entity.Property>));
        }

        [TestMethod]
        public void Execute_GetAssetGroup_ValidData()
        {
            //Act
            var actual = _assetGroupManager.GetAssetGroup(new Entity.AssetGroup() { Active = true, AssetGroupID = 1, AssetID = 1, Name = "Test" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            Assert.IsInstanceOfType(actual, typeof(List<Entity.AssetGroup>));
        }

        [TestMethod]
        public void Execute_GetAssetsByProperty_ValidData()
        {
            //Act
            var actual = _assetGroupManager.GetAssetsByProperty(new Entity.AssetGroup() { Active = true, AssetGroupID = 1, AssetID = 1, Name = "Test" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            Assert.IsInstanceOfType(actual, typeof(List<Entity.AssetsIdentifier>));
        }

        [TestMethod]
        public void Execute_GetAssetsByAssetGroup_ValidData()
        {
            //Act
            var actual = _assetGroupManager.GetAssetsByAssetGroup(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            Assert.IsInstanceOfType(actual, typeof(List<Entity.AssetGroup>));
        }

        [TestMethod]
        public void Execute_InsertAssetGroup_ValidData()
        {
            //Act
            var actual = _assetGroupManager.InsertAssetGroup("Test", true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
            Assert.IsInstanceOfType(actual, typeof(long));
        }

        [TestMethod]
        public void Execute_DeleteAssetGroupAssetRef_ValidData()
        {
            //Act
            _assetGroupManager.DeleteAssetGroupAssetRef(new Entity.AssetGroup() { Active = true, AssetGroupID = 1, AssetID = 1, Name = "Test" });

            //Assert
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void Execute_InsertBulkAssets_ValidData()
        {
            //Act
            var actual = _assetGroupManager.InsertBulkAssets("Test", 1, "Test", "Test");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            Assert.IsInstanceOfType(actual, typeof(List<Entity.StaggingBulkAsset>));
        }

        [TestMethod]
        public void Execute_BulkInsertStatus_ValidData()
        {
            //Act
            var actual = _assetGroupManager.BulkInsertStatus(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
            Assert.IsInstanceOfType(actual, typeof(long));
        }

        [TestMethod]
        public void Execute_UpdateAssetGroup_ValidData()
        {
            //Act
            var actual = _assetGroupManager.UpdateAssetGroup(new Entity.AssetGroup() { Active = true, AssetGroupID = 1, AssetID = 1, Name = "Test" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
            Assert.IsInstanceOfType(actual, typeof(long));
        }

        [TestMethod]
        public void Execute_InsertAssetGroupAssetRef_ValidData()
        {
            //Act
            var actual = _assetGroupManager.InsertAssetGroupAssetRef(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
            Assert.IsInstanceOfType(actual, typeof(long));
        }
    }
}

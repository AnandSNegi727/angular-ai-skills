using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ATI.Loyalty.Common.Data;
using Moq;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using ATI.Loyalty.Common.Shared.Entity;
using System.Collections.Generic;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class BucketTypeManagerTest
    {
        #region Variables
        private BucketTransactionManager _manager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Tests the initialize.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _manager = new BucketTransactionManager();
        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the clean up.
        /// </summary>
        [TestCleanup]
        public void TestCleanUp()
        {
            _manager = null;
        }
        #endregion

        #region Test Methods
       
        /// <summary>
        /// Gets the transaction type name reward.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_Reward()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.Reward));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("Reward", data);
        }

        /// <summary>
        /// Gets the transaction type name deposit.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_Deposit()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.Deposit));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("Deposit", data);
        }

        /// <summary>
        /// Gets the transaction type name adjustment.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_Adjustment()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.Adjustment));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("Adjustment", data);
        }

        /// <summary>
        /// Gets the transaction type name redeem.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_Redeem()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.Redeem));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("Redeem", data);
        }

        /// <summary>
        /// Gets the transaction type name withdraw.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_Withdraw()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.Withdraw));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("Withdraw", data);
        }

        /// <summary>
        /// Gets the transaction type name expire.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_Expire()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.Expire));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("Expire", data);
        }

        /// <summary>
        /// Gets the transaction type name void.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_Void()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.Void));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("Void", data);
        }

        /// <summary>
        /// Gets the transaction type name wat in.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_WATIn()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.WATIn));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("WATIn", data);
        }

        /// <summary>
        /// Gets the transaction type name wat out.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_WATOut()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.WATOut));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("WATOut", data);
        }

        /// <summary>
        /// Gets the transaction type name cep in.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_CEPIn()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.CEPIn));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("CEPIn", data);
        }

        /// <summary>
        /// Gets the transaction type name cep out.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_CEPOut()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.CEPOut));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("CEPOut", data);
        }

        /// <summary>
        /// Gets the transaction type name ncep in.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_NCEPIn()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.NCEPIn));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("NCEP IN (PBT Promo $Down)", data);
        }

        /// <summary>
        /// Gets the transaction type name ncep out.
        /// </summary>
        [TestMethod]
        public void GetTransactionTypeName_NCEPOut()
        {
            //Act
            string data = _manager.GetTransactionTypeName(Convert.ToInt64(BucketTransactionType.NCEPOut));

            //Assert
            Assert.IsNotNull(data);
            Assert.AreEqual("NCEP OUT (PBT Promo $Up)", data);
        }
        #endregion

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Utitlity;
using ATI.Loyalty.WebApp.Business;

namespace WebApp.UnitTest.Utitlity
{
    [TestClass]
    public class EncryptionUtilTest
    {
        private EncryptionUtil encryptionUtil;
        private string sourceString;
        private string cryptKey;

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            encryptionUtil = new EncryptionUtil();
            sourceString = "Actual";
            cryptKey = "Key";
        }
        #endregion

        #region Test Methods
        [TestMethod]
        public void TestEncryptionDecryptionTest()
        {
            //Arrange
            string encryptData = EncryptionUtil.Encrypt(sourceString, cryptKey);
            Assert.IsNotNull(encryptData);
            Assert.AreNotEqual(sourceString, encryptData);

            string decryptData = EncryptionUtil.Decrypt(encryptData, cryptKey);
            Assert.IsNotNull(decryptData);
            Assert.AreEqual(sourceString, decryptData);
            Assert.AreNotEqual(encryptData, decryptData);
        }

        #endregion
    }
}

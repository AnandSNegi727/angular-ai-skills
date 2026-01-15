using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Converter;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.Lite.Client.UnitTest.Converter
{
    [TestClass]
    public class BucketTransactionTypeToBoolConverterTest
    {
        private static BucketTransactionTypeToBoolConverter _targetToTest;

        [ClassInitialize]
        public static void BucketTransactionTypeToBoolConverterTestClassInitializer(TestContext ctx)
        {
            _targetToTest = new BucketTransactionTypeToBoolConverter();
        }

        [TestMethod]
        public void Test_Convert_WhenNCEPOut_ThenTrue()
        {
            // Arrange and Act
            var convertedValue = (bool)_targetToTest.Convert((object)BucketTransactionType.NCEPOut.Description(), typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsTrue(convertedValue);
        }

        [TestMethod]
        public void Test_Convert_WhenNCEPIn_ThenTrue()
        {
            // Arrange and Act
            var convertedValue = (bool)_targetToTest.Convert((object)BucketTransactionType.NCEPIn.Description(), typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsTrue(convertedValue);
        }

        [TestMethod]
        public void Test_Convert_WhenVoid_ThenTrue()
        {
            // Arrange and Act
            var convertedValue = (bool)_targetToTest.Convert((object)BucketTransactionType.Void, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsTrue(convertedValue);
        }

        [TestMethod]
        public void Test_Convert_WhenExpired_ThenTrue()
        {
            // Arrange and Act
            var convertedValue = (bool)_targetToTest.Convert((object)BucketTransactionType.Expired, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsTrue(convertedValue);
        }

        [TestMethod]
        public void Test_Convert_WhenDeleted_ThenTrue()
        {
            // Arrange and Act
            var convertedValue = (bool)_targetToTest.Convert((object)BucketTransactionType.Deleted, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsTrue(convertedValue);
        }

        [TestMethod]
        public void Test_Convert_WhenPurge_ThenTrue()
        {
            // Arrange and Act
            var convertedValue = (bool)_targetToTest.Convert((object)BucketTransactionType.Purge, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsTrue(convertedValue);
        }

        [TestMethod]
        public void Test_Convert_WhenRecovered_ThenTrue()
        {
            // Arrange and Act
            var convertedValue = (bool)_targetToTest.Convert((object)BucketTransactionType.Recovered, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsTrue(convertedValue);
        }

        [TestMethod]
        public void Test_Convert_WhenWATIn_ThenFalse()
        {
            // Arrange and Act
            var convertedValue = (bool)_targetToTest.Convert((object)BucketTransactionType.WATIn, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsFalse(convertedValue);
        }

        [TestMethod]
        public void Test_Convert_WhenEmptyValue_ThenFalse()
        {
            // Arrange and Act
            var convertedValue = (bool)_targetToTest.Convert((object)string.Empty, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsFalse(convertedValue);
        }

        [TestMethod]
        public void TestConvertBack_ExceptionResulted()
        {
            // Arrange and Act and Assert
            try
            {
                var result = _targetToTest.ConvertBack((object)false, typeof(bool), null, CultureInfo.CurrentCulture);
            }
            catch (NotImplementedException ex)
            {
                Assert.IsNotNull(ex);
            }
        }
    }
}

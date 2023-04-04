using ATI.Loyalty.Lite.Client.Converter;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.Windows;

namespace ATI.Loyalty.Lite.Client.UnitTest.Converter
{
    [TestClass]
    public class boolReadOnlyReverseConveterTest
    {
        private static boolReadOnlyReverseConveter _targetToTest;

        [ClassInitialize]
        public static void boolReadOnlyReverseConveterTestClassInitializer(TestContext ctx)
        {
            _targetToTest = new boolReadOnlyReverseConveter();
        }

        [TestMethod]
        public void TestConvert_WhenTrue_ItsNotReadonly()
        {
            // Arrange and Act
            var result = (bool)_targetToTest.Convert((object)true, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TestConvert_WhenFalse_ItsReadonly()
        {
            // Arrange and Act
            var result = (bool)_targetToTest.Convert((object)false, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void TestConvertBack_UnsetValue()
        {
            // Arrange and Act
            var result = (DependencyProperty)_targetToTest.ConvertBack((object)false, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.AreEqual(DependencyProperty.UnsetValue, result);
        }
    }
}

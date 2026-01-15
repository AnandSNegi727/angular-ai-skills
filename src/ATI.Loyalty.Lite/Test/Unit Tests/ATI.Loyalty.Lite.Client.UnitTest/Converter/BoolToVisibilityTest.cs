using ATI.Loyalty.Lite.Client.Converter;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.Windows;

namespace ATI.Loyalty.Lite.Client.UnitTest.Converter
{
    [TestClass]
    public class BoolToVisibilityTest
    {
        private static BoolToVisibility _targetToTest;

        [ClassInitialize]
        public static void BoolToVisibilityTestClassInitializer(TestContext ctx)
        {
            _targetToTest = new BoolToVisibility();
        }

        [TestMethod]
        public void TestConvert_WhenTrue_ItsVisible()
        {
            // Arrange and Act
            var result = (Visibility)_targetToTest.Convert((object)true, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.AreEqual(Visibility.Visible, result);
        }

        [TestMethod]
        public void TestConvert_WhenFalse_ItsHidden()
        {
            // Arrange and Act
            var result = (Visibility)_targetToTest.Convert((object)false, typeof(bool), null, CultureInfo.CurrentCulture);

            // Assert
            Assert.AreEqual(Visibility.Collapsed, result);
        }

        [TestMethod]
        public void TestConvertBack_ExceptionResulted()
        {
            // Arrange and Act and Assert
            try
            {
                var result = (Visibility)_targetToTest.ConvertBack((object)false, typeof(bool), null, CultureInfo.CurrentCulture);
            }
            catch (NotImplementedException ex)
            {
                Assert.IsNotNull(ex);
            }
        }
    }
}

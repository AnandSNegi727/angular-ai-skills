using ATI.Loyalty.Lite.Client.Converter;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.Windows;

namespace ATI.Loyalty.Lite.Client.UnitTest.Converter
{
    [TestClass]
    public class AppModeToVisibilityConverterTest
    {
        private static AppModeToVisibilityConverter _targetToTest;

        [ClassInitialize]
        public static void AppModeToVisibilityConverterTestClassInitializer(TestContext ctx)
        {
            _targetToTest = new AppModeToVisibilityConverter();
        }

        [TestMethod]
        public void Test_Convert_WhenFloating_ThenCollapsed()
        {
            // Arrange and Act
            var convertedValue = _targetToTest.Convert((object)AppMode.Floating, typeof(Visibility), null, CultureInfo.CurrentCulture);

            // Assert
            Visibility finalVisibility = (Visibility)convertedValue;
            Assert.IsNotNull(finalVisibility);
            Assert.AreEqual(Visibility.Collapsed, finalVisibility);
        }

        [TestMethod]
        public void Test_Convert_WhenDocked_ThenVisible()
        {
            // Arrange and Act
            var convertedValue = _targetToTest.Convert((object)AppMode.Docked, typeof(Visibility), null, CultureInfo.CurrentCulture);

            // Assert
            Visibility finalVisibility = (Visibility)convertedValue;
            Assert.IsNotNull(finalVisibility);
            Assert.AreEqual(Visibility.Visible, finalVisibility);
        }

        [TestMethod]
        public void TestConvertBack_ExceptionResulted()
        {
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

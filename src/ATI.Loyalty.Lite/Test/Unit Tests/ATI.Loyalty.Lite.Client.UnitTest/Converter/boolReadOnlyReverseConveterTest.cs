using ATI.Loyalty.Lite.Client.Converter;
using Microsoft.VisualStudio.TestTools.UnitTesting;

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
    }
}

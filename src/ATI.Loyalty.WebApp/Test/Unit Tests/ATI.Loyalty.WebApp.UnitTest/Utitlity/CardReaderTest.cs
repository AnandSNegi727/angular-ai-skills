using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Utitlity;

namespace WebApp.UnitTest.Utitlity
{
    [TestClass]
    public class CardReaderTest
    {
        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
        }
        #endregion

        #region Test Methods

        [TestMethod]
        public void GetUniversalPlayerIDWithNineDigitTest()
        {
            //Arrange
            bool isParsed;
            // 9 chars
            string rawData = "123456789";
            bool isCardSpwipe = false;
            string result = CardReader.GetUniversalPlayerID(rawData, CardTrack.Track1, out isParsed,out isCardSpwipe);
            Assert.AreEqual(rawData, result);
        }

        [TestMethod]
        public void GetUniversalPlayerIDWithNElevenDigitTest()
        {
            //Arrange
            bool isParsed;
            // 9 chars
            string rawData = "12345678901";
            bool isCardSpwipe = false;

            string result = CardReader.GetUniversalPlayerID(rawData, CardTrack.Track2, out isParsed,out isCardSpwipe);
            Assert.AreEqual(rawData, result);
        }

        #endregion Test Methods
    }
}

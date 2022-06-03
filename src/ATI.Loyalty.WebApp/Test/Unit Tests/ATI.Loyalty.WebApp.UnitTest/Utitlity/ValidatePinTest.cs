using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Utitlity;
using ATI.Loyalty.WebApp.Utitlity;

namespace WebApp.UnitTest.Utitlity
{
    [TestClass]
    public class ValidatePinTest
    {
        public ValidatePin validatePin;
        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            validatePin = new ValidatePin();
        }
        #endregion

        #region Test Methods

        [TestMethod]
        public void AscSeqValidationTest()
        {
            //Arrange
            string rawData = "123456789";
            var result = validatePin.AscSeqValidation(rawData);
            Assert.AreEqual(false, result);

            rawData = "246123";
            result = validatePin.AscSeqValidation(rawData);
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void DescSeqValidationTest()
        {
            //Arrange
            string rawData = "123456789";
            var result = validatePin.DescSeqValidation(rawData);
            Assert.AreEqual(true, result);

            rawData = "246123";
            result = validatePin.DescSeqValidation(rawData);
            Assert.AreEqual(true, result);
        }


        [TestMethod]
        public void SameDigitVallidationTest()
        {
            //Arrange
            string rawData = "1111111";
            var result = validatePin.SameDigitVallidation(rawData);
            Assert.AreEqual(false, result);

            rawData = "246123";
            result = validatePin.SameDigitVallidation(rawData);
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void BirthdayCombinationValidationTest()
        {
            //Arrange
            string rawData = "1111111";
            var result = validatePin.BirthdayCombinationValidation(rawData, DateTime.Today);
            Assert.AreEqual(true, result);
        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Utitlity;

namespace WebApp.UnitTest.Utitlity
{
    [TestClass]
    public class CurrencyHelperTest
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
        public void GetFormattedAmountTest()
        {
            //Arrange
            string result = CurrencyHelper.GetFormattedAmount("$", 1, 1);
            Assert.AreNotEqual(string.Empty, result);
        }

        #endregion Test Methods
    }
}

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ATI.Loyalty.WebApp.Utitlity;
using System.Web.UI.WebControls;

namespace WebApp.UnitTest.Utitlity
{
    [TestClass]
    public class FormValidatorTest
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
        public void IsRequiredWithNullTextBoxTest()
        {
            //Arrange
            Label label = new Label();
            bool result = FormValidator.IsRequired(new TextBox(), label, "test");

            Assert.AreEqual(true, result);
            Assert.AreEqual("test Is Required.", label.Text);
        }

        [TestMethod]
        public void IsRequiredTest()
        {
            //Arrange
            TextBox textBox = new TextBox() { Text = "test" };
            Label label = new Label();
            bool result = FormValidator.IsRequired(textBox, label, "test");

            Assert.AreEqual(false, result);
        }

        #endregion Test Methods
    }
}

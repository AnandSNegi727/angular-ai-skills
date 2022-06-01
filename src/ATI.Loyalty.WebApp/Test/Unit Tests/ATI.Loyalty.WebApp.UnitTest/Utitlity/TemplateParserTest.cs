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
    public class TemplateParserTest
    {
        private TemplateParser templateParser;
        private readonly string sampleXML = "<?xml version=\"1.0\" encoding=\"utf-16\"?><myDataz xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><listS><sog><field1>123</field1><field2>a</field2><field3>b</field3></sog><sog><field1>456</field1><field2>c</field2><field3>d</field3></sog></listS></myDataz>";

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            templateParser = new TemplateParser();
        }
        #endregion

        #region Test Methods

        [TestMethod]
        public void ParseTemplateTest()
        {
            //Arrange
             var result = TemplateParser.Parse(sampleXML);
            if (result.Settings != null)
                Assert.IsTrue(true);
            else
                Assert.Fail();
        }
        #endregion

        [TestMethod]
        public void ParseCardTemplateTest()
        {
            //Arrange
            var result = TemplateParser.ParseCardTemplate(sampleXML, new CardPrintInfo());
            if (result.Length > 0 || !string.IsNullOrEmpty(result))
                Assert.IsTrue(true);
            else
                Assert.Fail();
        }
    }
}

using ATI.Loyalty.WebApp.Handlers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ATI.Loyalty.WebApp.UnitTest.Handler
{
    [TestClass]
    public class AlivenessHandlerTest
    {

        [TestMethod]
        public void ProcessRequest_ShouldReturnOk_WhenAlivenessCheckSucceeds()
        {
            // Arrange
            var fakeLogger = new Mock<Serilog.ILogger>().Object;
            ATI.Loyalty.Common.Container.Unity.RegisterInstance<Serilog.ILogger>(fakeLogger);

            var handler = new AlivenessHandler();

            var stringWriter = new StringWriter();
            var httpResponse = new HttpResponse(stringWriter);
            var httpRequest = new HttpRequest("", "http://localhost/alive", "");
            var httpContext = new HttpContext(httpRequest, httpResponse);

            // Act
            handler.ProcessRequest(httpContext);
            // Assert
            Assert.AreEqual((int)HttpStatusCode.OK, httpContext.Response.StatusCode);
            StringAssert.Contains(stringWriter.ToString(), "Aliveness check successful");
        }
    }
}

using Ati.Buckets.Models.BO.BucketStore;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.WebApp.Handlers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ATI.Loyalty.WebApp.UnitTest.Handler
{
    [TestClass]
    public class ReadinessHandlerTests
    {
        [TestMethod]
        public void ProcessRequest_ShouldReturnSuccess_Readiness_Passed()
        {
            // Arrange
            var handler = new ReadinessHandler();
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.ConnectionStrings.ConnectionStrings.Clear();
            config.ConnectionStrings.ConnectionStrings.Add(
                new ConnectionStringSettings("LoyaltyConnString",
                    "Data Source=core-w2k19-10.dev.local;Initial Catalog=LoyaltyDB_16_0;User ID=sa;Password=@ATISecure1;pooling=true;Max Pool Size=300;application name=LoyaltyWebApp")
            );
            config.Save(ConfigurationSaveMode.Modified, true);
            ConfigurationManager.RefreshSection("connectionStrings");

            var result = new ApiClientConfiguration(It.IsAny<Serilog.ILogger>(), It.IsAny<string>());
            var stringWriter = new StringWriter();
            var httpResponse = new HttpResponse(stringWriter);
            var httpRequest = new HttpRequest("", "http://localhost/ready", "");
            var httpContext = new HttpContext(httpRequest, httpResponse);

            // Act
            handler.ProcessRequest(httpContext);

            // Assert
            Assert.IsTrue(httpResponse.StatusCode == (int)HttpStatusCode.OK);
        }


        [TestMethod]
        public void ProcessRequest_ShouldReturnException()
        {
            // Arrange
            var handler = new ReadinessHandler();
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.ConnectionStrings.ConnectionStrings.Clear();
            config.ConnectionStrings.ConnectionStrings.Add(
                new ConnectionStringSettings("FakeConString",
                    "Data Source=core-w2k19-10.dev.local;Initial Catalog=LoyaltyDB_16_0;User ID=sa;Password=@ATISecure1;pooling=true;Max Pool Size=300;application name=LoyaltyWebApp")
            );
            config.Save(ConfigurationSaveMode.Modified, true);
            ConfigurationManager.RefreshSection("connectionStrings");

            var result = new ApiClientConfiguration(It.IsAny<Serilog.ILogger>(), It.IsAny<string>());
            var stringWriter = new StringWriter();
            var httpResponse = new HttpResponse(stringWriter);
            var httpRequest = new HttpRequest("", "http://localhost/ready", "");
            var httpContext = new HttpContext(httpRequest, httpResponse);

            // Act
            handler.ProcessRequest(httpContext);

            // Assert
            Assert.IsTrue(httpResponse.StatusCode == (int)HttpStatusCode.InternalServerError);
        }

        [TestMethod]
        public void ProcessRequest_ShouldReturnServiceUnavailable_HealthCheckDisabled()
        {
            // Arrange
            var handler = new ReadinessHandler();
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.ConnectionStrings.ConnectionStrings.Clear();
            config.ConnectionStrings.ConnectionStrings.Add(
                new ConnectionStringSettings("LoyaltyConnString",
                    "Data Source=core-w2k19-10.dev.local;Initial Catalog=LoyaltyDB_16_0;User ID=sa;Password=@ATISecure1;pooling=true;Max Pool Size=300;application name=LoyaltyWebApp")
            );
            config.Save(ConfigurationSaveMode.Modified, true);
            ConfigurationManager.RefreshSection("connectionStrings");

            var stateField = typeof(ReadinessHandler)
            .GetField("_state", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var state = stateField.GetValue(handler);
            var isEnabledProp = state.GetType().GetProperty("IsEnabled");
            isEnabledProp.SetValue(state, false);

            var result = new ApiClientConfiguration(It.IsAny<Serilog.ILogger>(), It.IsAny<string>());
            var stringWriter = new StringWriter();
            var httpResponse = new HttpResponse(stringWriter);
            var httpRequest = new HttpRequest("", "http://localhost/ready", "");
            var httpContext = new HttpContext(httpRequest, httpResponse);

            // Act
            handler.ProcessRequest(httpContext);

            // Assert
            Assert.IsTrue(httpResponse.StatusCode == (int)HttpStatusCode.ServiceUnavailable);
        }
    }
}

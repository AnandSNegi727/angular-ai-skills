using Ati.Buckets.Models.BO.BucketStore;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Data.Interface;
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
using System.Reflection;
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
            var fakeApiClient = new ATI.Loyalty.Common.Data2.BucketsApiHelper.ApiClientConfiguration(null, "fake-connection");

            var fakeSystemSettingsDal = new Mock<ATI.Loyalty.Common.Data2.DAL.Abstractions.ISystemSettingsDal>();
            fakeSystemSettingsDal.Setup(x => x.GetSettingByName("Backend.Api.Address"))
                                 .Returns("https://olty-dev16-rhel.dev.local/loyalty.backendapi");
            fakeSystemSettingsDal.Setup(x => x.GetSettingByName("BucketManagement.Api.Address"))
                                 .Returns("https://olty-dev16-rhel.dev.local/loyalty.bucketmanagementapi");

            typeof(ATI.Loyalty.Common.Data2.BucketsApiHelper.ApiClientConfiguration)
                .GetField("_systemSettingDal", BindingFlags.NonPublic | BindingFlags.Static)
                ?.SetValue(null, fakeSystemSettingsDal.Object);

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
            var fakeSystemSettingsDal = new Mock<ATI.Loyalty.Common.Data2.DAL.Abstractions.ISystemSettingsDal>();
            fakeSystemSettingsDal.Setup(x => x.GetSettingByName(It.IsAny<string>()))
                                 .Throws(new Exception("Simulated DAL failure"));

            // Inject mock into ApiClientConfiguration
            typeof(ATI.Loyalty.Common.Data2.BucketsApiHelper.ApiClientConfiguration)
            .GetField("_systemSettingDal", BindingFlags.NonPublic | BindingFlags.Static)
            ?.SetValue(null, fakeSystemSettingsDal.Object);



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
            var fakeApiClient = new ATI.Loyalty.Common.Data2.BucketsApiHelper.ApiClientConfiguration(null, "fake-connection");

            var fakeSystemSettingsDal = new Mock<ATI.Loyalty.Common.Data2.DAL.Abstractions.ISystemSettingsDal>();
            fakeSystemSettingsDal.Setup(x => x.GetSettingByName("Backend.Api.Address"))
                                 .Returns("https://olty-dev16-rhel.dev.local/loyalty.backendapi");
            fakeSystemSettingsDal.Setup(x => x.GetSettingByName("BucketManagement.Api.Address"))
                                 .Returns("https://olty-dev16-rhel.dev.local/loyalty.bucketmanagementapi");

            typeof(ATI.Loyalty.Common.Data2.BucketsApiHelper.ApiClientConfiguration)
                .GetField("_systemSettingDal", BindingFlags.NonPublic | BindingFlags.Static)
                ?.SetValue(null, fakeSystemSettingsDal.Object);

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

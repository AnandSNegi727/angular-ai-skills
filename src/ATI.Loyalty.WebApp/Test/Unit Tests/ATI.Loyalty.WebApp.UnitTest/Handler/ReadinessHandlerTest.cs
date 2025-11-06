using Ati.Buckets.Models.BO.BucketStore;
using ATI.EAPI.Framework.Http.HealthChecks;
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
        public void ProcessRequest_ShouldReturnInternalServerError_WhenExceptionOccurs()
        {
            // Arrange
            var fakeLogger = new Mock<Serilog.ILogger>().Object;
            ATI.Loyalty.Common.Container.Unity.RegisterInstance<Serilog.ILogger>(fakeLogger);
            ATI.Loyalty.Common.Container.Unity.RegisterInstance(new HealthCheckState());

            // Mock a checker that throws
            var throwingChecker = new Mock<ATI.EAPI.Framework.Http.HealthChecks.IHealthChecker>();
            throwingChecker.Setup(x => x.Name).Returns("sql");
            throwingChecker.Setup(x => x.IsHealthyAsync())
                           .ThrowsAsync(new Exception("Simulated exception in checker"));

            ATI.Loyalty.Common.Container.Unity.RegisterInstance<ATI.EAPI.Framework.Http.HealthChecks.IHealthChecker>(
                "SqlHealthChecker", throwingChecker.Object);

            // We still need the second checker to resolve
            var okChecker = new Mock<ATI.EAPI.Framework.Http.HealthChecks.IHealthChecker>();
            okChecker.Setup(x => x.Name).Returns("multiapi");
            okChecker.Setup(x => x.IsHealthyAsync()).ReturnsAsync(true);

            ATI.Loyalty.Common.Container.Unity.RegisterInstance<ATI.EAPI.Framework.Http.HealthChecks.IHealthChecker>(
                "MultiApiHealthChecker", okChecker.Object);

            // Act
            var handler = new ReadinessHandler();

            var stringWriter = new StringWriter();
            var httpResponse = new HttpResponse(stringWriter);
            var httpRequest = new HttpRequest("", "http://localhost/ready", "");
            var httpContext = new HttpContext(httpRequest, httpResponse);

            // Act
            handler.ProcessRequest(httpContext);

            // Assert
            Assert.AreEqual((int)HttpStatusCode.InternalServerError, httpResponse.StatusCode);
        }

        [TestMethod]

        public void ProcessRequest_ShouldReturnServiceUnavailable_HealthCheckDisabled()

        {
            // Arrange

            var fakeLogger = new Mock<Serilog.ILogger>().Object;

            ATI.Loyalty.Common.Container.Unity.RegisterInstance<Serilog.ILogger>(fakeLogger);

            ATI.Loyalty.Common.Container.Unity.RegisterInstance(new HealthCheckState());

            var fakeSqlChecker = new Mock<ATI.EAPI.Framework.Http.HealthChecks.IHealthChecker>();

            fakeSqlChecker.Setup(x => x.Name).Returns("sql");

            fakeSqlChecker.Setup(x => x.IsHealthyAsync()).ReturnsAsync(true);

            var fakeMultiApiChecker = new Mock<ATI.EAPI.Framework.Http.HealthChecks.IHealthChecker>();

            fakeMultiApiChecker.Setup(x => x.Name).Returns("multiapi");

            fakeMultiApiChecker.Setup(x => x.IsHealthyAsync()).ReturnsAsync(true);

            ATI.Loyalty.Common.Container.Unity.RegisterInstance<ATI.EAPI.Framework.Http.HealthChecks.IHealthChecker>(

                "SqlHealthChecker", fakeSqlChecker.Object);

            ATI.Loyalty.Common.Container.Unity.RegisterInstance<ATI.EAPI.Framework.Http.HealthChecks.IHealthChecker>(

                "MultiApiHealthChecker", fakeMultiApiChecker.Object);

            var handler = new ReadinessHandler();

            var fakeSystemSettingsDal = new Mock<ATI.Loyalty.Common.Data2.DAL.Abstractions.ISystemSettingsDal>();

            fakeSystemSettingsDal.Setup(x => x.GetSettingByName("Backend.Api.Address"))

                                 .Returns("https://olty-dev16-rhel.dev.local/loyalty.backendapi");

            fakeSystemSettingsDal.Setup(x => x.GetSettingByName("BucketManagement.Api.Address"))

                                 .Returns("https://olty-dev16-rhel.dev.local/loyalty.bucketmanagementapi");

            typeof(ATI.Loyalty.Common.Data2.BucketsApiHelper.ApiClientConfiguration)

                .GetField("_systemSettingDal", BindingFlags.NonPublic | BindingFlags.Static)

                ?.SetValue(null, fakeSystemSettingsDal.Object);

            // Disable health check

            var stateField = typeof(ReadinessHandler)

                .GetField("_state", BindingFlags.NonPublic | BindingFlags.Instance);

            var state = stateField.GetValue(handler);

            var isEnabledProp = state.GetType().GetProperty("IsEnabled");

            isEnabledProp.SetValue(state, false);

            // Setup context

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

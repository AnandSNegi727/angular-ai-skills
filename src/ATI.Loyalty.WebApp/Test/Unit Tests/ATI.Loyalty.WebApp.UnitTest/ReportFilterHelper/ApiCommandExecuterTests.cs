using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.ReportFilterHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.WebApp.Entity;

namespace BUSINESS.ReportFilterHelper.Tests
{
    [TestClass]
    public class ApiCommandExecuterTests
    {
        [TestMethod]
        public void Execute_WithStatusCommand_ReturnsStatusDictionary()
        {
            // Arrange
            var reportCommandJson = new ReportCommandJsonModel
            {
                CommandName = "STATUS"
            };

            var sessionInfo = new SessionInfo(); // Populate if needed

            var executor = new ApiCommandExecuter(reportCommandJson, sessionInfo);

            // Act
            var result = executor.Execute(DateTime.Now);

            // Assert
            Assert.IsNotNull(result);
            var dict = result as Dictionary<int, string>;
            Assert.IsNotNull(dict);
            Assert.AreEqual(3, dict.Count);
            Assert.AreEqual("All", dict[2]);
            Assert.AreEqual("Active", dict[1]);
            Assert.AreEqual("Inactive", dict[0]);
        }
    }
}
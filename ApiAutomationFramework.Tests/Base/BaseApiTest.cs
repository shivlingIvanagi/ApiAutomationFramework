namespace ApiAutomationFramework.Tests.Base
{
    using System;
    using ApiAutomationFramework.Core.Http;
    using ApiAutomationFramework.Core.Reporting;
    using ApiAutomationFramework.Core.Reporting.Models;
    using NUnit.Framework;

    public abstract class BaseApiTest
    {
        protected ApiClient Client;
        protected TestReport Report;

        [SetUp]
        public void SetUp()
        {
            Client = new ApiClient();
            Report = new TestReport
            {
                StartTime = DateTime.Now,
                TestName = TestContext.CurrentContext.Test.FullName
            };
        }

        [TearDown]
        public void TearDown()
        {
            Report.EndTime = DateTime.Now;
            Report.Status = TestContext.CurrentContext.Result.Outcome.Status.ToString();

            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                Report.ErrorMessage = TestContext.CurrentContext.Result.Message;
            }

            ReportGenerator.AddReport(Report);
            Client?.Dispose();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            var reportPath = $"reports/test-report-{DateTime.Now:yyyyMMdd-HHmmss}.html";
            ReportGenerator.GenerateHtmlReport(reportPath);

            var jsonReportPath = $"reports/test-report-{DateTime.Now:yyyyMMdd-HHmmss}.json";
            ReportGenerator.GenerateJsonReport(jsonReportPath);

            TestContext.WriteLine($"HTML Report generated at: {reportPath}");
            TestContext.WriteLine($"JSON Report generated at: {jsonReportPath}");
        }
    }
}

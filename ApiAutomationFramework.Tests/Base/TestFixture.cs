namespace ApiAutomationFramework.Tests.Base
{
    using NUnit.Framework;

    [SetUpFixture]
    public class TestFixture
    {
        [OneTimeSetUp]
        public void GlobalSetup()
        {
            TestContext.WriteLine("=== Starting Test Execution ===");
            TestContext.WriteLine($"Environment: {System.Environment.GetEnvironmentVariable("TEST_ENV") ?? "Dev"}");
        }

        [OneTimeTearDown]
        public void GlobalTeardown()
        {
            TestContext.WriteLine("=== Test Execution Completed ===");
        }
    }
}
namespace ApiAutomationFramework.Tests.Tests.ReqRes
{
    using System.Net;
    using System.Threading.Tasks;
    using ApiAutomationFramework.Core.Assertions;
    using ApiAutomationFramework.Core.Http;
    using ApiAutomationFramework.Tests.Base;
    using NUnit.Framework;

    [TestFixture]
    [Category("ReqRes")]
    [Category("Users")]
    public class UserApiTests : BaseApiTest
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Environment.SetEnvironmentVariable("TEST_ENV", "ReqRes");
        }

        [Test]
        [Description("Verify GET users with pagination")]
        public async Task GetUsers_WithPagination_ShouldReturnCorrectPage()
        {
            // Arrange
            var request = ApiRequestBuilder.Create()
                .Get()
                .WithEndpoint("/api/users")
                .WithQueryParam("page", "2")
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);
            ApiAssertions.AssertJsonPath(response, "page", "2");

            var data = response.GetBodyAsJson();
            Assert.That(data["data"], Is.Not.Null);
        }

        [Test]
        [Description("Verify POST creates user successfully")]
        public async Task CreateUser_ShouldReturn201()
        {
            // Arrange
            var newUser = new
            {
                name = "John Doe",
                job = "Software Engineer"
            };

            var request = ApiRequestBuilder.Create()
                .Post()
                .WithEndpoint("/api/users")
                .WithBody(newUser)
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.Created);

            var user = response.GetBodyAsJson();
            Assert.That(user["id"], Is.Not.Null);
            Assert.That(user["createdAt"], Is.Not.Null);
        }
    }
}

namespace ApiAutomationFramework.Tests.Tests.JsonPlaceholder
{
    using System.Net;
    using System.Threading.Tasks;
    using ApiAutomationFramework.Core.Assertions;
    using ApiAutomationFramework.Core.Http;
    using ApiAutomationFramework.Core.Utilities.TestData;
    using ApiAutomationFramework.Tests.Base;
    using NUnit.Framework;

    [TestFixture]
    [Category("JsonPlaceholder")]
    [Category("Users")]
    public class UsersApiTests : BaseApiTest
    {
        private const string UsersEndpoint = "/users";

        [Test]
        [Description("Verify GET all users returns 200 and 10 users")]
        public async Task GetAllUsers_ShouldReturn200_With10Users()
        {
            // Arrange
            var request = ApiRequestBuilder.Create()
                .Get()
                .WithEndpoint(UsersEndpoint)
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);
            ApiAssertions.AssertJsonArrayNotEmpty(response);

            var users = response.GetBodyAsJsonArray();
            Assert.That(users.Count, Is.EqualTo(10), "Should return 10 users");
        }

        [Test]
        [Description("Verify GET user by ID returns correct user structure")]
        public async Task GetUserById_ShouldReturnValidUserStructure()
        {
            // Arrange
            int userId = 1;
            var request = ApiRequestBuilder.Create()
                .Get()
                .WithEndpoint($"{UsersEndpoint}/{userId}")
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);

            var user = response.GetBodyAsJson();
            Assert.That(user["id"], Is.Not.Null);
            Assert.That(user["name"], Is.Not.Null);
            Assert.That(user["username"], Is.Not.Null);
            Assert.That(user["email"], Is.Not.Null);
            Assert.That(user["address"], Is.Not.Null);
            Assert.That(user["phone"], Is.Not.Null);
            Assert.That(user["website"], Is.Not.Null);
            Assert.That(user["company"], Is.Not.Null);
        }

        [Test]
        [Description("Verify POST creates a new user")]
        public async Task CreateUser_WithValidData_ShouldReturn201()
        {
            // Arrange
            var newUser = new
            {
                name = TestDataGenerator.GenerateFirstName() + " " + TestDataGenerator.GenerateLastName(),
                username = TestDataGenerator.GenerateUsername(),
                email = TestDataGenerator.GenerateEmail(),
                phone = TestDataGenerator.GeneratePhone(),
                website = "test.com",
                company = new
                {
                    name = TestDataGenerator.GenerateCompany()
                }
            };

            var request = ApiRequestBuilder.Create()
                .Post()
                .WithEndpoint(UsersEndpoint)
                .WithBody(newUser)
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.Created);

            var createdUser = response.GetBodyAsJson();
            Assert.That(createdUser["id"], Is.Not.Null);
        }

        [Test, TestCaseSource(nameof(GetUserIds))]
        [Description("Data-driven test: Verify multiple users exist")]
        public async Task GetUser_ForMultipleIds_ShouldReturn200(int userId)
        {
            // Arrange
            var request = ApiRequestBuilder.Create()
                .Get()
                .WithEndpoint($"{UsersEndpoint}/{userId}")
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);
            ApiAssertions.AssertJsonPath(response, "id", userId);
        }

        private static int[] GetUserIds()
        {
            return new[] { 1, 2, 3, 4, 5 };
        }
    }
}

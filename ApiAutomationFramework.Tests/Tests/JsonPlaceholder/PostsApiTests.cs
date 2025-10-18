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
    [Category("Posts")]
    public class PostsApiTests : BaseApiTest
    {
        private const string PostsEndpoint = "/posts";

        [Test]
        [Description("Verify GET all posts returns 200 and valid data")]
        public async Task GetAllPosts_ShouldReturn200_WithValidData()
        {
            // Arrange
            var request = ApiRequestBuilder.Create()
                .Get()
                .WithEndpoint(PostsEndpoint)
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);
            ApiAssertions.AssertResponseTime(response, 2000);
            ApiAssertions.AssertJsonArrayNotEmpty(response);

            var posts = response.GetBodyAsJsonArray();
            Assert.That(posts.Count, Is.EqualTo(100), "Should return 100 posts");
        }

        [Test]
        [Description("Verify GET single post by ID returns correct post")]
        public async Task GetPostById_ShouldReturnCorrectPost()
        {
            // Arrange
            int postId = 1;
            var request = ApiRequestBuilder.Create()
                .Get()
                .WithEndpoint($"{PostsEndpoint}/{postId}")
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);
            ApiAssertions.AssertJsonPath(response, "id", postId);
            ApiAssertions.AssertJsonPath(response, "userId", "1");

            var post = response.GetBodyAsJson();
            Assert.That(post["title"], Is.Not.Null);
            Assert.That(post["body"], Is.Not.Null);
        }

        [Test]
        [Description("Verify POST creates a new post successfully")]
        public async Task CreatePost_WithValidData_ShouldReturn201()
        {
            // Arrange
            var newPost = new
            {
                title = $"Test Post {TestDataGenerator.GenerateGuid()}",
                body = "This is a test post body",
                userId = 1
            };

            var request = ApiRequestBuilder.Create()
                .Post()
                .WithEndpoint(PostsEndpoint)
                .WithBody(newPost)
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.Created);

            var createdPost = response.GetBodyAsJson();
            Assert.That(createdPost["id"], Is.Not.Null);
            Assert.That(createdPost["title"].ToString(), Is.EqualTo(newPost.title));
        }

        [Test]
        [Description("Verify PUT updates an existing post")]
        public async Task UpdatePost_WithValidData_ShouldReturn200()
        {
            // Arrange
            int postId = 1;
            var updatedPost = new
            {
                id = postId,
                title = "Updated Title",
                body = "Updated Body",
                userId = 1
            };

            var request = ApiRequestBuilder.Create()
                .Put()
                .WithEndpoint($"{PostsEndpoint}/{postId}")
                .WithBody(updatedPost)
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);
            ApiAssertions.AssertJsonPath(response, "id", postId);
            ApiAssertions.AssertJsonPath(response, "title", "Updated Title");
        }

        [Test]
        [Description("Verify DELETE removes a post")]
        public async Task DeletePost_ShouldReturn200()
        {
            // Arrange
            int postId = 1;
            var request = ApiRequestBuilder.Create()
                .Delete()
                .WithEndpoint($"{PostsEndpoint}/{postId}")
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);
        }

        [Test]
        [Description("Verify GET posts with query parameters filters correctly")]
        public async Task GetPostsByUserId_ShouldReturnFilteredPosts()
        {
            // Arrange
            var request = ApiRequestBuilder.Create()
                .Get()
                .WithEndpoint(PostsEndpoint)
                .WithQueryParam("userId", "1")
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);

            var posts = response.GetBodyAsJsonArray();
            Assert.That(posts.Count, Is.GreaterThan(0));

            // Verify all posts belong to userId 1
            foreach (var post in posts)
            {
                Assert.That(post["userId"].ToString(), Is.EqualTo("1"));
            }
        }

        [Test]
        [Description("Verify GET non-existent post returns 404")]
        public async Task GetNonExistentPost_ShouldReturn404()
        {
            // Arrange
            var request = ApiRequestBuilder.Create()
                .Get()
                .WithEndpoint($"{PostsEndpoint}/99999")
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.NotFound);
        }
    }
}

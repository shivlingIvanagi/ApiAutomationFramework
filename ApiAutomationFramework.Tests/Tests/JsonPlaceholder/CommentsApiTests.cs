namespace ApiAutomationFramework.Tests.Tests.JsonPlaceholder
{
    using System.Net;
    using System.Threading.Tasks;
    using ApiAutomationFramework.Core.Assertions;
    using ApiAutomationFramework.Core.Http;
    using ApiAutomationFramework.Tests.Base;
    using NUnit.Framework;

    [TestFixture]
    [Category("JsonPlaceholder")]
    [Category("Comments")]
    [Parallelizable(ParallelScope.All)]
    public class CommentsApiTests : BaseApiTest
    {
        private const string CommentsEndpoint = "/comments";

        [Test]
        [Description("Verify GET comments for a specific post")]
        public async Task GetCommentsByPostId_ShouldReturnFilteredComments()
        {
            // Arrange
            var request = ApiRequestBuilder.Create()
                .Get()
                .WithEndpoint(CommentsEndpoint)
                .WithQueryParam("postId", "1")
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);
            ApiAssertions.AssertJsonArrayNotEmpty(response);

            var comments = response.GetBodyAsJsonArray();
            foreach (var comment in comments)
            {
                Assert.That(comment["postId"].ToString(), Is.EqualTo("1"));
                Assert.That(comment["email"], Is.Not.Null);
            }
        }

        [Test]
        [Description("Verify comment structure contains required fields")]
        public async Task GetComment_ShouldHaveRequiredFields()
        {
            // Arrange
            var request = ApiRequestBuilder.Create()
                .Get()
                .WithEndpoint($"{CommentsEndpoint}/1")
                .Build();

            // Act
            var response = await Client.SendAsync(request);
            Report.ResponseTimeMs = response.ResponseTimeMs;

            // Assert
            ApiAssertions.AssertStatusCode(response, HttpStatusCode.OK);

            var comment = response.GetBodyAsJson();
            Assert.Multiple(() =>
            {
                Assert.That(comment["postId"], Is.Not.Null, "postId should exist");
                Assert.That(comment["id"], Is.Not.Null, "id should exist");
                Assert.That(comment["name"], Is.Not.Null, "name should exist");
                Assert.That(comment["email"], Is.Not.Null, "email should exist");
                Assert.That(comment["body"], Is.Not.Null, "body should exist");
            });
        }
    }
}

namespace ApiAutomationFramework.Core.Assertions
{
    using System.Net;
    using System.Threading.Tasks;
    using ApiAutomationFramework.Core.Http;
    using ApiAutomationFramework.Core.Utilities.Validation;
    using NUnit.Framework;

    public static class ApiAssertions
    {
        public static void AssertStatusCode(ApiResponse response, HttpStatusCode expectedStatus)
        {
            Assert.That(response.StatusCode, Is.EqualTo(expectedStatus),
                $"Expected status {expectedStatus} but got {response.StatusCode}");
        }

        public static void AssertContainsHeader(ApiResponse response, string headerName)
        {
            Assert.That(response.Headers.ContainsKey(headerName), Is.True,
                $"Response should contain header '{headerName}'");
        }

        public static void AssertBodyContains(ApiResponse response, string expectedText)
        {
            Assert.That(response.Body, Does.Contain(expectedText),
                $"Response body should contain '{expectedText}'");
        }

        public static void AssertJsonPath(ApiResponse response, string jsonPath, object expectedValue)
        {
            var json = response.GetBodyAsJson();
            var token = json.SelectToken(jsonPath);

            Assert.That(token, Is.Not.Null, $"JSON path '{jsonPath}' should exist");
            Assert.That(token.ToString(), Is.EqualTo(expectedValue.ToString()),
                $"Value at path '{jsonPath}' should be '{expectedValue}'");
        }

        public static async Task AssertSchemaValid(ApiResponse response, string schemaFileName)
        {
            var result = await SchemaValidator.ValidateFromFileAsync(response.Body, schemaFileName);
            Assert.That(result.IsValid, Is.True,
                $"Response should match schema. Errors: {string.Join(", ", result.Errors)}");
        }

        public static void AssertResponseTime(ApiResponse response, long maxAllowedMs)
        {
            Assert.That(response.ResponseTimeMs, Is.LessThanOrEqualTo(maxAllowedMs),
                $"Response time {response.ResponseTimeMs}ms exceeded maximum allowed {maxAllowedMs}ms");
        }

        public static void AssertNotNull(object obj, string message = "Object should not be null")
        {
            Assert.That(obj, Is.Not.Null, message);
        }

        public static void AssertJsonArrayNotEmpty(ApiResponse response)
        {
            var array = response.GetBodyAsJsonArray();
            Assert.That(array.Count, Is.GreaterThan(0), "JSON array should not be empty");
        }
    }
}

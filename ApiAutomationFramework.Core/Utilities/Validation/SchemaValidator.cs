namespace ApiAutomationFramework.Core.Utilities.Validation
{
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using NJsonSchema;

    public class SchemaValidator
    {
        public static async Task<ValidationResult> ValidateAsync(string jsonData, string schemaJson)
        {
            var schema = await JsonSchema.FromJsonAsync(schemaJson);
            var errors = schema.Validate(jsonData);

            return new ValidationResult
            {
                IsValid = !errors.Any(),
                Errors = errors.Select(e => e.ToString()).ToList()
            };
        }

        public static async Task<ValidationResult> ValidateFromFileAsync(string jsonData, string schemaFilePath)
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", "Schemas", schemaFilePath);
            var schemaJson = await File.ReadAllTextAsync(fullPath);
            return await ValidateAsync(jsonData, schemaJson);
        }
    }
}
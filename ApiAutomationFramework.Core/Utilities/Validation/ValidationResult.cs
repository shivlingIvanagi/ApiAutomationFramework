namespace ApiAutomationFramework.Core.Utilities.Validation
{
    using System.Collections.Generic;

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
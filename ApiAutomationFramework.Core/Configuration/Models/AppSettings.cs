namespace ApiAutomationFramework.Core.Configuration.Models
{
    using System.Collections.Generic;

    public class AppSettings
    {
        public Dictionary<string, EnvironmentConfig> Environments { get; set; }
        public TestSettings TestSettings { get; set; }
    }
}
namespace ApiAutomationFramework.Core.Configuration.Models
{
    public class EnvironmentConfig
    {
        public string BaseUrl { get; set; }
        public int Timeout { get; set; }
        public AuthConfig Auth { get; set; }
        public string DatabaseConnectionString { get; set; }
    }
}
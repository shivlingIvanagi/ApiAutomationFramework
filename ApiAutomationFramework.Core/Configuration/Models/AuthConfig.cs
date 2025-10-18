namespace ApiAutomationFramework.Core.Configuration.Models
{
    public class AuthConfig
    {
        public string Type { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ApiKey { get; set; }
        public string TokenEndpoint { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
    }
}
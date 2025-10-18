namespace ApiAutomationFramework.Core.Configuration
{
    using System;
    using System.IO;
    using ApiAutomationFramework.Core.Configuration.Models;
    using Microsoft.Extensions.Configuration;

    public class ConfigManager
    {
        private static ConfigManager _instance;
        private readonly IConfiguration _configuration;
        private AppSettings _settings;
        private static readonly object _lock = new object();

        private ConfigManager()
        {
            var environment = Environment.GetEnvironmentVariable("TEST_ENV") ?? "Dev";
            var configPath = Path.Combine(Directory.GetCurrentDirectory(), "Config");

            _configuration = new ConfigurationBuilder()
                .SetBasePath(configPath)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            _settings = _configuration.Get<AppSettings>();
        }

        public static ConfigManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        _instance ??= new ConfigManager();
                    }
                }
                return _instance;
            }
        }

        public EnvironmentConfig GetCurrentEnvironment()
        {
            var envName = Environment.GetEnvironmentVariable("TEST_ENV") ?? "Dev";
            return _settings.Environments[envName];
        }

        public TestSettings GetTestSettings() => _settings.TestSettings;
    }
}

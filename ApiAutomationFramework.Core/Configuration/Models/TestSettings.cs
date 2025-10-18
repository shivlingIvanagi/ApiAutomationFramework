namespace ApiAutomationFramework.Core.Configuration.Models
{
    public class TestSettings
    {
        public int RetryCount { get; set; }
        public int MaxParallelTests { get; set; }
        public string ReportPath { get; set; }
        public string LogPath { get; set; }
    }
}
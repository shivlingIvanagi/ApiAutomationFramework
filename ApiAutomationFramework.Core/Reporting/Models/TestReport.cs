namespace ApiAutomationFramework.Core.Reporting.Models
{
    using System;
    using System.Collections.Generic;

    public class TestReport
    {
        public string TestName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }
        public string ErrorMessage { get; set; }
        public List<string> Logs { get; set; } = new List<string>();
        public long ResponseTimeMs { get; set; }
    }
}
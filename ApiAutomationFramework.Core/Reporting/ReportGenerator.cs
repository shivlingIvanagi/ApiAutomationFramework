namespace ApiAutomationFramework.Core.Reporting
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using ApiAutomationFramework.Core.Reporting.Models;
    using Newtonsoft.Json;

    public class ReportGenerator
    {
        private static readonly List<TestReport> Reports = new List<TestReport>();

        public static void AddReport(TestReport report)
        {
            Reports.Add(report);
        }

        public static void GenerateHtmlReport(string outputPath)
        {
            var html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html><html><head>");
            html.AppendLine("<title>API Test Report</title>");
            html.AppendLine("<style>");
            html.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; background-color: #f5f5f5; }");
            html.AppendLine("h1 { color: #333; }");
            html.AppendLine("table { border-collapse: collapse; width: 100%; margin-top: 20px; background-color: white; }");
            html.AppendLine("th, td { border: 1px solid #ddd; padding: 12px; text-align: left; }");
            html.AppendLine("th { background-color: #4CAF50; color: white; }");
            html.AppendLine(".passed { background-color: #d4edda; }");
            html.AppendLine(".failed { background-color: #f8d7da; }");
            html.AppendLine(".summary { background-color: white; padding: 20px; margin-bottom: 20px; border-radius: 5px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }");
            html.AppendLine("</style>");
            html.AppendLine("</head><body>");

            html.AppendLine($"<h1>API Test Execution Report</h1>");
            html.AppendLine($"<p>Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>");

            html.AppendLine("<div class='summary'>");
            html.AppendLine($"<h2>Summary</h2>");
            html.AppendLine($"<p><strong>Total Tests:</strong> {Reports.Count}</p>");
            html.AppendLine($"<p><strong>Passed:</strong> {Reports.Count(r => r.Status == "Passed")}</p>");
            html.AppendLine($"<p><strong>Failed:</strong> {Reports.Count(r => r.Status == "Failed")}</p>");
            var passRate = Reports.Count > 0 ? (Reports.Count(r => r.Status == "Passed") * 100.0 / Reports.Count).ToString("F2") : "0";
            html.AppendLine($"<p><strong>Pass Rate:</strong> {passRate}%</p>");
            html.AppendLine("</div>");

            html.AppendLine("<table>");
            html.AppendLine("<tr><th>Test Name</th><th>Status</th><th>Duration (s)</th><th>Response Time (ms)</th><th>Error</th></tr>");

            foreach (var report in Reports)
            {
                var duration = (report.EndTime - report.StartTime).TotalSeconds;
                var rowClass = report.Status == "Passed" ? "passed" : "failed";
                html.AppendLine($"<tr class='{rowClass}'>");
                html.AppendLine($"<td>{report.TestName}</td>");
                html.AppendLine($"<td>{report.Status}</td>");
                html.AppendLine($"<td>{duration:F2}</td>");
                html.AppendLine($"<td>{report.ResponseTimeMs}</td>");
                html.AppendLine($"<td>{report.ErrorMessage ?? "N/A"}</td>");
                html.AppendLine("</tr>");
            }

            html.AppendLine("</table>");
            html.AppendLine("</body></html>");

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, html.ToString());
        }

        public static void GenerateJsonReport(string outputPath)
        {
            var json = JsonConvert.SerializeObject(Reports, Formatting.Indented);
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, json);
        }

        public static void ClearReports()
        {
            Reports.Clear();
        }
    }
}

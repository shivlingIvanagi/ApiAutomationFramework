namespace ApiAutomationFramework.Core.Utilities.Logging
{
    using System;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using NLog;

    public class LogManager
    {
        private static readonly Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        public static void LogInfo(string message) => Logger.Info(message);

        public static void LogDebug(string message) => Logger.Debug(message);

        public static void LogWarn(string message) => Logger.Warn(message);

        public static void LogError(string message, Exception ex = null) => Logger.Error(ex, message);

        public static void LogRequest(HttpRequestMessage request, string body = null)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"=== REQUEST [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ===");
            sb.AppendLine($"Method: {request.Method}");
            sb.AppendLine($"URI: {request.RequestUri}");
            sb.AppendLine($"Headers: {string.Join(", ", request.Headers.Select(h => $"{h.Key}={string.Join(",", h.Value)}"))}");
            if (!string.IsNullOrEmpty(body))
                sb.AppendLine($"Body: {body}");
            Logger.Info(sb.ToString());
        }

        public static void LogResponse(HttpResponseMessage response, string body = null)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"=== RESPONSE [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ===");
            sb.AppendLine($"Status: {(int)response.StatusCode} {response.StatusCode}");
            sb.AppendLine($"Headers: {string.Join(", ", response.Headers.Select(h => $"{h.Key}={string.Join(",", h.Value)}"))}");
            if (!string.IsNullOrEmpty(body))
                sb.AppendLine($"Body: {body}");
            Logger.Info(sb.ToString());
        }
    }
}

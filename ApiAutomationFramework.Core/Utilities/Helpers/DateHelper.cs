namespace ApiAutomationFramework.Core.Utilities.Helpers
{
    using System;

    public static class DateHelper
    {
        public static string GetCurrentDate(string format = "yyyy-MM-dd")
        {
            return DateTime.Now.ToString(format);
        }

        public static string GetFutureDate(int days, string format = "yyyy-MM-dd")
        {
            return DateTime.Now.AddDays(days).ToString(format);
        }

        public static string GetPastDate(int days, string format = "yyyy-MM-dd")
        {
            return DateTime.Now.AddDays(-days).ToString(format);
        }

        public static long GetUnixTimestamp()
        {
            return ((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds();
        }
    }
}
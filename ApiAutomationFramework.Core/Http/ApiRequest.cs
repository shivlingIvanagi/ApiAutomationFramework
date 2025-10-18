namespace ApiAutomationFramework.Core.Http
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using Newtonsoft.Json;

    public class ApiRequest
    {
        public HttpMethod Method { get; set; }
        public string Endpoint { get; set; } // This should be only the relative path (e.g., "users/123")
        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
        public Dictionary<string, string> QueryParams { get; set; } = new Dictionary<string, string>();
        public object Body { get; set; }

        public HttpRequestMessage Build()
        {
            // 1. Start with the relative endpoint path
            var requestUriString = Endpoint;

            if (QueryParams.Any())
            {
                // 2. Build the query string
                var query = string.Join("&", QueryParams.Select(kv =>
                    $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}"));

                // 3. Append the query string to the relative path
                requestUriString = $"{Endpoint}?{query}";
            }

            // 4. CRITICAL FIX: Pass the combined relative path/query string (requestUriString)
            //    instead of a UriBuilder object. This forces HttpClient to prepend the BaseAddress.
            var request = new HttpRequestMessage(Method, requestUriString);

            foreach (var header in Headers)
            {
                request.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            if (Body != null)
            {
                var json = JsonConvert.SerializeObject(Body);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            return request;
        }
    }
}

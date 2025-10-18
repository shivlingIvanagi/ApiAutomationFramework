namespace ApiAutomationFramework.Core.Http
{
    using System.Collections.Generic;
    using System.Net;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class ApiResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public string Body { get; set; }
        public bool IsSuccess { get; set; }
        public long ResponseTimeMs { get; set; }

        public T GetBody<T>()
        {
            return JsonConvert.DeserializeObject<T>(Body);
        }

        public JObject GetBodyAsJson()
        {
            return JObject.Parse(Body);
        }

        public JArray GetBodyAsJsonArray()
        {
            return JArray.Parse(Body);
        }
    }
}
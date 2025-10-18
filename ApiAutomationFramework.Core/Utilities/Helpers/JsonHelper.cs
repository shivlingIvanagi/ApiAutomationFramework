namespace ApiAutomationFramework.Core.Utilities.Helpers
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public static class JsonHelper
    {
        public static string Serialize(object obj, bool indented = true)
        {
            return JsonConvert.SerializeObject(obj, indented ? Formatting.Indented : Formatting.None);
        }

        public static T Deserialize<T>(string json)
        {
            return JsonConvert.DeserializeObject<T>(json);
        }

        public static bool IsValidJson(string json)
        {
            try
            {
                JToken.Parse(json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static JToken GetValueByPath(string json, string path)
        {
            var jObject = JObject.Parse(json);
            return jObject.SelectToken(path);
        }
    }
}
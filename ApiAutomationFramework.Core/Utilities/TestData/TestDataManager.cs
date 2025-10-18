namespace ApiAutomationFramework.Core.Utilities.TestData
{
    using System.Collections.Generic;
    using System.IO;
    using Newtonsoft.Json;

    public class TestDataManager
    {
        public static T LoadFromJson<T>(string fileName)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", "Json", fileName);
            var json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<T>(json);
        }

        public static List<Dictionary<string, object>> LoadTestDataSet(string fileName)
        {
            return LoadFromJson<List<Dictionary<string, object>>>(fileName);
        }
    }
}
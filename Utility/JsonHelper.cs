using Newtonsoft.Json;

namespace NetworkProgCS_DZ_09_EXA.Utility;

public static class JsonHelper
{
    public static T Deserialize<T>(string jsonData) => JsonConvert.DeserializeObject<T>(jsonData);
}

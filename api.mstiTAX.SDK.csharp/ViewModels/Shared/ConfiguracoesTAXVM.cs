using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    public class ConfiguracoesTAXVM
    {
        [JsonProperty(Order = 1)]
        public string TokenIBPT { get; set; }
    }
}

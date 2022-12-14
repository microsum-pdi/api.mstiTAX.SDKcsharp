using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    public class ItemFiscalRegraVM
    {
        /// <summary>
        /// NCM - Nomenclatura Comum no Mercosul
        /// </summary>
        [JsonProperty(Order = 1)]
        public string NCM { get; set; }
    }
}

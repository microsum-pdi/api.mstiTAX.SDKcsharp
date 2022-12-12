using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input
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

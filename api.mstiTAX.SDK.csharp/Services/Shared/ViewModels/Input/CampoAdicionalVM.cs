using api.mstiTAX.SDK.csharp.Enums;
using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input
{
    public class CampoAdicionalVM
    {
        /// <summary>
        /// Nome do campo adicional
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Campo { get; set; }

        [JsonProperty(Order = 2)]
        public ETipoDados Tipo { get; set; }

        /// <summary>
        /// Valor do campo adicional
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Valor { get; set; }
    }
}

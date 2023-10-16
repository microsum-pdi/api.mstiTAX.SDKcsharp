using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    public class FiltroGenerico
    {
        /// <summary>
        /// Quantidade de registros a serem recuperados
        /// </summary>
        [JsonProperty(Order = 1)]
        public int? Limit { get; set; }

        /// <summary>
        /// Número da página de dados
        /// </summary>
        [JsonProperty(Order = 2)]
        public int? Skip { get; set; }

        /// <summary>
        /// Termo de pesquisa genérico
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Filter { get; set; } = "";
    }
}
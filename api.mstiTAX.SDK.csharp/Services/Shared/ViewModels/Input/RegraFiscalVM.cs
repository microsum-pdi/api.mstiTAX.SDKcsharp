using api.mstiTAX.SDK.csharp.Enums;
using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input
{
    public class RegraFiscalVM
    {
        /// <summary>
        /// Identificador único da regra no banco de dados
        /// </summary>
        [JsonProperty(Order = 1)]
        public string? Id { get; set; }

        /// <summary>
        /// Indica que esta é uma regra padrão, definida pela Microsum, portanto, não pode ser editada pelo usuário comum
        /// <para>Sim/Não</para> 
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Padrao { get; set; }

        [JsonProperty(Order = 3)]
        public ETipoRegra Tipo { get; set; }

        /// <summary>
        /// Indica se a regra está ativa ou inativa
        /// Regras padrões, definidas pela Microsum, poderão ser inativadas pelo usuário comum
        /// <para>Sim/Não</para> 
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Ativa { get; set; }

        /// <summary>
        /// Texto que descreve a regra
        /// </summary>
        [JsonProperty(Order = 5)]
        public string Descricao { get; set; }

        /// <summary>
        /// Embasamento legal para aplicação da regra
        /// </summary>
        [JsonProperty(Order = 6)]
        public string? EmbasamentoLegal { get; set; }

        /// <summary>
        /// Data de início de validade da regra. Apartir de qual data ela passará a ser processada
        /// </summary>
        [JsonProperty(Order = 7)]

        public DateTime? VigenciaInicio { get; set; }

        /// <summary>
        /// Data final da validade da regra. Define até que data ela será processada
        /// </summary>
        [JsonProperty(Order = 8)]
        public DateTime? VigenciaFim { get; set; }

        /// <summary>
        /// Condição para que os manipuladores da regra sejam executados
        /// </summary>
        [JsonProperty(Order = 9)]
        public string? Condicao { get; set; }

        /// <summary>
        /// Cenário fiscal, para aplicação da regra
        /// </summary>
        [JsonProperty(Order = 10)]
        public CenarioFiscalRegraVM? CenarioFiscal { get; set; }

        /// <summary>
        /// Item fiscal, para o qual a regra deverá ser aplicada (opcional)
        /// </summary>
        [JsonProperty(Order = 11)]
        public ItemFiscalRegraVM? ItemFiscal { get; set; }

        /// <summary>
        /// Conjunto de ações a serem executadas no DF-e, caso a condição seja verdadeira
        /// </summary>
        [JsonProperty(Order = 12)]
        public ICollection<ManipuladorVM> Manipuladores { get; set; }
    }
}

using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.NFSe
{
    [JsonSchemaExtensionData("example",
@"{
  ""CenarioFiscal"": {
    ""Prestador"": {
      ""CodigoCidade"": ""5208707"",
      ""CodigoPais"": ""1058"",
      ""PessoaTipo"": ""Jurídica""
    },
    ""Tomador"": {
      ""CodigoCidade"": ""5208707"",
      ""CodigoPais"": ""1058"",
      ""PessoaTipo"": ""Física""
    },
    ""CodigoPaisPrestacao"": ""1058"",
    ""CodigoCidadePrestacao"": ""5208707"",
    ""NaturezaDaOperacao"": ""Prestação de serviços gerais""
  },
  ""Itens"": [
    {
      ""Item"": 1,
      ""cTribNac"": ""123"",
      ""cTribMun"": ""456"",
      ""cNBS"": ""789"",
      ""ValorServico"": 150.85,
      ""vDescCond"": 0.0,
      ""vDescIncond"": 0.05
    },
    {
      ""Item"": 2,
      ""cTribNac"": ""123"",
      ""cTribMun"": ""456"",
      ""cNBS"": ""789"",
      ""ValorServico"": 250.85,
      ""vDescCond"": 0.0,
      ""vDescIncond"": 0.05
    }
  ]
}")]
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class OperacaoComercialNFSeVM
    {
        public CenarioFiscalOperacaoComercialNFSeVM CenarioFiscal { get; set; }

        public ItemComercialNFSeVM[] Itens { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ItemComercialNFSeVM
    {
        /// <summary>
        /// Número sequencial do serviço
        /// </summary>
        [JsonProperty(Order = 1)]
        public int Item { get; set; }

        /// <summary>
        /// Código de Tributação Nacional
        /// </summary>
        [JsonProperty(Order = 2)]
        public string cTribNac { get; set; }

        /// <summary>
        /// Código de Tributação Municipal
        /// </summary>
        [JsonProperty(Order = 2)]
        public string cTribMun { get; set; }

        /// <summary>
        /// Código da Nomenclatura Brasileira de Serviços (NBS)
        /// </summary>
        [JsonProperty(Order = 3)]
        public string cNBS { get; set; }

        /// <summary>
        /// Valor da prestação do serviço
        /// </summary>
        [JsonProperty(Order = 4)]
        public double ValorServico { get; set; }

        /// <summary>
        /// Valor do desconto condicionado
        /// </summary>
        [JsonProperty(Order = 5)]
        public double vDescCond { get; set; }

        /// <summary>
        /// Valor do desconto incondicionado
        /// </summary>
        [JsonProperty(Order = 6)]
        public double vDescIncond { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class CenarioFiscalOperacaoComercialNFSeVM
    {
        [JsonProperty(Order = 1)]
        public EntidadeComercialOperacaoComercialNFSeVM Prestador { get; set; }

        [JsonProperty(Order = 2)]
        public EntidadeComercialOperacaoComercialNFSeVM Tomador { get; set; }

        /// <summary>
        /// Código do país de prestação do serviço (Tabela de Países BACEN)
        /// </summary>
        [JsonProperty(Order = 3)]
        public string CodigoPaisPrestacao { get; set; }

        /// <summary>
        /// Código da cidade de prestação do serviço
        /// </summary>
        [JsonProperty(Order = 4)]
        public string CodigoCidadePrestacao { get; set; }

        /// <summary>
        /// Descrição da natureza da operação
        /// </summary>
        [JsonProperty(Order = 5)]
        public string NaturezaDaOperacao { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class EntidadeComercialOperacaoComercialNFSeVM
    {
        [JsonProperty(Order = 1)]
        public string CodigoCidade { get; set; }

        [JsonProperty(Order = 2)]
        public string CodigoPais { get; set; }

        /// <summary>
        /// Tipo da pessoa: 'Física' ou 'Jurídica'
        /// </summary>
        [JsonProperty(Order = 3)]
        public string PessoaTipo { get; set; }
    }
}

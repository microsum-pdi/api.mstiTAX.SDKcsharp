using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace api.mstiTAX.SDK.csharp.ViewModels.NFSe
{
    [JsonSchemaExtensionData("example",
@"{
  ""Padrao"": ""Não"",
  ""AtualizacaoResponsavel"": ""usuario@dominio.com.br"",
  ""Tipo"": ""Item"",
  ""Ativa"": ""Sim"",
  ""Descricao"": ""Cálculo de imposto de serviços"",
  ""EmbasamentoLegal"": ""Link da lei, decreto, norma técnica, etc"",
  ""VigenciaInicio"": ""1970-01-01T00:00:00.000Z"",
  ""VigenciaFim"": ""1970-01-01T00:00:00.000Z"",
  ""Condicao"": """",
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
    ""cPaisPrestacao"": ""1058"",
    ""cCidadePrestacao"": ""5208707"",
    ""NaturezaDaOperacao"": ""Prestação de serviços diversos""
  },
  ""ItemFiscal"": {
    ""cTribNac"": ""123"",
    ""cTribMun"": ""456"",
    ""cNBS"": ""789""
  },
  ""Manipuladores"": [
        {
            ""Campo"": ""Imposto.VariaveisFiscais.@trib_tribMun_tribISSQN"",
            ""Valor"": ""Valor(1)""
        }
  ],
  ""EvitarRegras"": [
    ""Nome da primeira regra a ser evitada"", ""Nome da segunda regra a ser evitada""
  ]
}")]
    public class RegraFiscalNFSeVM
    {
        public void RemoveCaracteresIlegais()
        {
            Descricao = Descricao.Replace(";", ",");
            EmbasamentoLegal = EmbasamentoLegal?.Replace(";", ",");
            foreach (var item in Manipuladores.ToList())
            {
                item.Valor = item.Valor.Replace(";", ",");
            }
        }

        /// <summary>
        /// Identificador único da regra no banco de dados
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Id { get; set; }

        /// <summary>
        /// Descrição do responsável pela última atualização da regra
        /// </summary>
        [JsonProperty(Order = 2)]
        public string AtualizacaoResponsavel { get; set; } = "MICROSUM TECNOLOGIA";

        /// <summary>
        /// Data da última atualização da regra (formato yyyy-MM-dd hh:mm:ss)
        /// </summary>
        [JsonProperty(Order = 3)]
        public DateTime? AtualizacaoData { get; set; }

        /// <summary>
        /// Indica que esta é uma regra padrão, definida pela Microsum, portanto, não pode ser editada pelo usuário comum
        /// <para>Sim/Não</para> 
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Padrao { get; set; }

        [JsonProperty(Order = 5)]
        public TaxETipoRegraNFSe Tipo { get; set; }

        /// <summary>
        /// Indica se a regra está ativa ou inativa
        /// Regras padrões, definidas pela Microsum, poderão ser inativadas pelo usuário comum
        /// <para>Sim/Não</para> 
        /// </summary>
        [JsonProperty(Order = 6)]
        public string Ativa { get; set; }

        /// <summary>
        /// Texto que descreve a regra
        /// </summary>
        [JsonProperty(Order = 7)]
        public string Descricao { get; set; }

        /// <summary>
        /// Embasamento legal para aplicação da regra
        /// </summary>
        [JsonProperty(Order = 8)]
        public string EmbasamentoLegal { get; set; }

        /// <summary>
        /// Data de início de validade da regra. Apartir de qual data ela passará a ser processada
        /// </summary>
        [JsonProperty(Order = 9)]

        public DateTime? VigenciaInicio { get; set; }

        /// <summary>
        /// Data final da validade da regra. Define até que data ela será processada
        /// </summary>
        [JsonProperty(Order = 10)]
        public DateTime? VigenciaFim { get; set; }

        /// <summary>
        /// Condição para que os manipuladores da regra sejam executados
        /// </summary>
        [JsonProperty(Order = 11)]
        public string Condicao { get; set; }

        /// <summary>
        /// Cenário fiscal, para aplicação da regra
        /// </summary>
        [JsonProperty(Order = 12)]
        public CenarioFiscalRegraNFSeVM CenarioFiscal { get; set; }

        /// <summary>
        /// Item fiscal, para o qual a regra deverá ser aplicada (opcional)
        /// </summary>
        [JsonProperty(Order = 13)]
        public ItemFiscalRegraNFSeVM ItemFiscal { get; set; }

        /// <summary>
        /// Conjunto de ações a serem executadas no DF-e, caso a condição seja verdadeira
        /// </summary>
        [JsonProperty(Order = 14)]
        public ICollection<ManipuladorVM> Manipuladores { get; set; }

        /// <summary>
        /// Conjunto de regras à serem evitadas, durante o processamento da regra atual
        /// </summary>
        [JsonProperty(Order = 15)]
        public ICollection<string> EvitarRegras { get; set; }
    }

    public class ItemFiscalRegraNFSeVM
    {
        /// <summary>
        /// Código de Tributação Nacional
        /// </summary>
        [JsonProperty(Order = 1)]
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

        public bool AlgumCampoPreenchido()
        {
            if (!string.IsNullOrEmpty(cTribNac)) return true;
            if (!string.IsNullOrEmpty(cTribMun)) return true;
            if (!string.IsNullOrEmpty(cNBS)) return true;

            return false;
        }
    }

    public class CenarioFiscalRegraNFSeVM
    {
        [JsonProperty(Order = 1)]
        public EntidadeComercialRegraFiscalNFSeVM Prestador { get; set; }

        [JsonProperty(Order = 2)]
        public EntidadeComercialRegraFiscalNFSeVM Tomador { get; set; }

        /// <summary>
        /// Código do país de prestação do serviço (Tabela de Países BACEN)
        /// </summary>
        [JsonProperty(Order = 3)]
        public string cPaisPrestacao { get; set; }

        /// <summary>
        /// Código da cidade de prestação do serviço
        /// </summary>
        [JsonProperty(Order = 4)]
        public string cCidadePrestacao { get; set; }

        /// <summary> 
        /// Natureza da operação
        /// </summary> 
        [JsonProperty(Order = 5)]
        public string NaturezaDaOperacao { get; set; }

        public bool AlgumCampoPreenchido()
        {
            if (!string.IsNullOrEmpty(cPaisPrestacao)) return true;
            if (!string.IsNullOrEmpty(cCidadePrestacao)) return true;
            if (!string.IsNullOrEmpty(NaturezaDaOperacao)) return true;
            if (Prestador != null && Prestador.AlgumCampoPreenchido()) return true;
            if (Tomador != null && Tomador.AlgumCampoPreenchido()) return true;

            return false;
        }
    }

    /// <summary>
    /// Informações do prestador/tomador do serviço
    /// </summary>
    public class EntidadeComercialRegraFiscalNFSeVM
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

        internal bool AlgumCampoPreenchido()
        {
            if (!string.IsNullOrEmpty(CodigoCidade)) return true;
            if (!string.IsNullOrEmpty(CodigoPais)) return true;
            if (!string.IsNullOrEmpty(PessoaTipo)) return true;

            return false;
        }
    }
}
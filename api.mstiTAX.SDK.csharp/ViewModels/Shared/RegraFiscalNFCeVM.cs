using api.mstiTAX.SDK.csharp.Enums;
using NJsonSchema.Annotations;
using System;
using System.Collections.Generic;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [JsonSchemaExtensionData("example",
@"{
    ""Padrao"": ""Não"",
    ""Ativa"": ""Sim"",
    ""Tipo"": ""Imposto"",
    ""Descricao"": ""ICMS - Emissão de NFC-e por Simples Nacional para destinatário não contribuinte, dentro do estado e NCM 12345678"",
    ""EmbasamentoLegal"": ""Descrição do embasamento legal (leis, normas técnicas, etc.) para aplicação desta regra"",
    ""VigenciaInicio"": ""2020-01-01"",
    ""VigenciaFim"": ""2050-12-31"",
    ""Condicao"": ""(Item.NCM = '12345678' AND Item.CamposAdicionais.CodigoGrupo = 'G_123')"",
    ""CenarioFiscal"": {
        ""emitente"": {
            ""uf"": ""GO"",
            ""contribuinteICMS"": ""Sim"",
            ""regimeTributario"": 1,
            ""indIEDest"": 1,
            ""camposAdicionais"": [
             {
                ""campo"": ""CampoAdicionalTexto"",
                ""tipo"": ""Numerico"",
                ""valor"": 10
             }
            ]
    },
        ""destinatario"": {
            ""uf"": ""GO"",
            ""contribuinteICMS"": ""Sim"",
            ""regimeTributario"": 1,
            ""indIEDest"": 1,
            ""camposAdicionais"": [
             {
                ""campo"": ""CampoAdicionalTexto"",
                ""tipo"": ""Texto"",
                ""valor"": ""ValorQualquer""
             }
            ]
    },
        ""finNFe"": 1,
        ""destinacao"": 1,
        ""localDestinacao"": 1,
        ""operacao"": 1,
        ""operacaoInternacional"": ""Não"",
        ""camposAdicionais"": [
        {
            ""campo"": ""CampoAdicionalTexto"",
            ""tipo"": ""Texto"",
            ""valor"": ""ValorQualquer""
        }
    ]
  },
""Manipuladores"": [
        {
            ""Campo"": ""Imposto.VariaveisFiscais.@CFOP"",
            ""Valor"": ""Valor(5101)""
        },
        {
            ""Campo"": ""Imposto.VariaveisFiscais.@SN_CSOSN"",
            ""Valor"": ""Valor(102)""
        }
    ]
}")]
    public class RegraFiscalNFCeVM : RegraFiscalVM
    {
        public RegraFiscalNFCeVM(string Padrao, TaxETipoRegra Tipo, string Ativa, string Descricao, string EmbasamentoLegal, 
            DateTime? VigenciaInicio,DateTime? VigenciaFim, string Condicao, ItemFiscalRegraVM ItemFiscal, 
            CenarioFiscalRegraVM cenarioFiscal, ICollection<ManipuladorVM> Manipuladores, ICollection<string>EvitarRegras )
            : base(Padrao, Tipo, Ativa, Descricao, EmbasamentoLegal, VigenciaInicio, VigenciaFim,
             Condicao, cenarioFiscal, ItemFiscal, Manipuladores, EvitarRegras)
        { }
    }
}
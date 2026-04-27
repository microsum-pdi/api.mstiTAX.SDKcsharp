using NJsonSchema.Annotations;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [JsonSchemaExtensionData("example",
@"{
    ""Padrao"": ""Não"",
    ""AtualizacaoResponsavel"": ""usuario@dominio.com.br"",
    ""Tipo"": ""Imposto"",    
    ""Ativa"": ""Sim"",    
    ""Descricao"": ""ICMS - Emissão de NF-e por Simples Nacional para destinatário não contribuinte, dentro do estado e NCM 12345678"",
    ""EmbasamentoLegal"": ""Descrição do embasamento legal (leis, normas técnicas, etc.) para aplicação desta regra"",
    ""VigenciaInicio"": ""2020-01-01"",
    ""VigenciaFim"": ""2050-12-31"",
    ""Condicao"": ""(Item.NCM = '12345678')"",
    ""CenarioFiscal"": {
        ""emitente"": {
            ""uf"": ""GO"",
            ""contribuinteICMS"": ""Sim"",
            ""regimeTributario"": 1,
            ""LucroRealNaoCumulativo"": ""Sim"",
            ""LucroRealCumulativo"": ""Não"",
            ""IndustrialOuEquiparado"": ""Não"",
            ""indIEDest"": 1,
            ""PCredSN"": 0
        },
        ""destinatario"": {
            ""uf"": ""TO"",
            ""contribuinteICMS"": ""Sim"",
            ""regimeTributario"": 2,
            ""LucroRealNaoCumulativo"": ""Sim"",
            ""LucroRealCumulativo"": ""Não"",
            ""IndustrialOuEquiparado"": ""Não"",
            ""indIEDest"": 1,
            ""PCredSN"": 0
        },
        ""finNFe"": 1,
        ""destinacao"": 1,
        ""localDestinacao"": 1,
        ""operacao"": 1,
        ""operacaoInternacional"": ""Não"",
        ""naturezaDaOperacao"": ""Venda de produtos""
  },
""ItemFiscal"":{
        ""NCM"": [""01022990"", ""01022980""],
        ""ANP"": [""123"", ""456""]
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
    public class RegraFiscalNFeVM : RegraFiscalVM
    {
    }
}

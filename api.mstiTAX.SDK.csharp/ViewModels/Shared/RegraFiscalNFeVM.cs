using api.mstiTAX.SDK.csharp.Enums;
using NJsonSchema.Annotations;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [JsonSchemaExtensionData("example",
@"{
    ""Padrao"": ""Não"",
    ""Tipo"": ""Imposto"",    
    ""Ativa"": ""Sim"",    
    ""Descricao"": ""ICMS - Emissão de NF-e por Simples Nacional para destinatário não contribuinte, dentro do estado e NCM 12345678"",
    ""EmbasamentoLegal"": ""Descrição do embasamento legal (leis, normas técnicas, etc.) para aplicação desta regra"",
    ""VigenciaInicio"": ""2020-01-01"",
    ""VigenciaFim"": ""2050-12-31"",
    ""Condicao"": ""(Item.NCM = '12345678' AND Item.CamposAdicionais.CodigoGrupo = 'G_123')"",
    ""CenarioFiscal"": {
        ""emitente"": {
            ""uf"": ""GO"",
            ""contribuinteICMS"": ""Sim"",
            ""regimeTributario"": 1,
            ""LucroRealNaoCumulativo"": ""Sim"",
            ""LucroRealCumulativo"": ""Não"",
            ""IndustrialOuEquiparado"": ""Não"",
            ""indIEDest"": 1,
            ""PCredSN"": 0,
            ""camposAdicionais"": [
             {
                ""campo"": ""CampoAdicionalTexto"",
                ""tipo"": ""Numerico"",
                ""valor"": 10
             }
            ]
    },
        ""destinatario"": {
            ""uf"": ""TO"",
            ""contribuinteICMS"": ""Sim"",
            ""regimeTributario"": 2,
            ""LucroRealNaoCumulativo"": ""Sim"",
            ""LucroRealCumulativo"": ""Não"",
            ""IndustrialOuEquiparado"": ""Não"",
            ""indIEDest"": 1,
            ""PCredSN"": 0,            
            ""camposAdicionais"": [
             {
                ""campo"": ""CampoAdicionalTexto"",
                ""tipo"": ""Numerico"",
                ""valor"": 10
             }
            ]
    },
        ""finNFe"": 1,
        ""destinacao"": 1,
        ""localDestinacao"": 1,
        ""operacao"": 1,
        ""operacaoInternacional"": ""Não"",
        ""naturezaDaOperacao"": ""Venda de produtos"",
        ""camposAdicionais"": [
        {
            ""campo"": ""CampoAdicionalTexto"",
            ""tipo"": ""Texto"",
            ""valor"": ""ValorQualquer""
        }
    ]
  },
""ItemFiscal"":{
        ""NCM"": """",
        ""ANP"": [""123"", ""456""]
  },
""Manipuladores"": [
        {
            ""Campo"": ""Prod.CFOP"",
            ""Valor"": ""Valor(5101)""
        },
        {
            ""Campo"": ""Imposto.ICMS.ICMSSN102.CSOSN"",
            ""Valor"": ""Valor(102)""
        },
        {
            ""Campo"": ""Imposto.ICMS.ICMSSN102.ValorBaseICMS"",
            ""Valor"": ""Funcao(Item.Quantidade * Item.ValorUnitario - Item.Desconto + (Item.Seguro + Item.Frete + Item.Despesas))""
        }
    ]
}")]
    public class RegraFiscalNFeVM : RegraFiscalVM
    {
        public RegraFiscalNFeVM(string Padrao, TaxETipoRegra Tipo, string Ativa, string Descricao, string? EmbasamentoLegal, 
            DateTime? VigenciaInicio,DateTime? VigenciaFim, string? Condicao, CenarioFiscalRegraVM? cenarioFiscal, 
            ItemFiscalRegraVM? ItemFiscal, ICollection<ManipuladorVM> Manipuladores, ICollection<string> EvitarRegras)
            : base(Padrao, Tipo, Ativa, Descricao, EmbasamentoLegal, VigenciaInicio, VigenciaFim,
             Condicao, cenarioFiscal, ItemFiscal, Manipuladores, EvitarRegras)
        { }
    }
}

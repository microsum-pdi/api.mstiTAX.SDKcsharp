using api.mstiTAX.SDK.csharp.Services.NFe;
using Newtonsoft.Json;
using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using api.mstiTAX.SDK.csharp.ViewModels.Config;

namespace api.mstiTAX.SDK.csharp.Tests.NFe
{
    public class NFeRegrasFiscaisServicesTests
    {
        private NFeRegrasFiscaisServices nFeRegrasFiscaisServices;

        private TaxResultVM<RegraFiscalVM> regra;

        public NFeRegrasFiscaisServicesTests()
        {
            regra = new();
            nFeRegrasFiscaisServices = new(new ConfigAmbienteSDK(Token, URL));
        }

        public async Task GetData()
        {
            if(regra?.GetFirstData()?.Id != null)
            {
                return;
            }

            string jsonData = @"{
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
                ""camposAdicionais"": [
                  {
                    ""campo"": ""CampoAdicionalTexto"",
                    ""tipo"": ""Texto"",
                    ""valor"": ""ValorQualquer""
                  }
                ]
              },
              ""ItemFiscal"": {
                ""NCM"": """"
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
            }";

            regra.Data.Add(JsonConvert.DeserializeObject<RegraFiscalVM>(jsonData));

            regra = await nFeRegrasFiscaisServices.Incluir(regra.GetFirstData());
        }

        [Fact]
        public async Task IncluirRegra()
        {
            await GetData();

            TaxResultVM<RegraFiscalVM> regraPack = await nFeRegrasFiscaisServices.Incluir(regra.GetFirstData());
            Assert.Equal(TaxEHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task DuplicarRegra()
        {
            await GetData();

            string idRegra = regra.GetFirstData().Id;

            TaxResultVM<RegraFiscalVM> regraPack = await nFeRegrasFiscaisServices.Duplicar(idRegra);
            Assert.Equal(TaxEHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task AtualizaRegra()
        {
            await GetData();

            regra.GetFirstData().Descricao = "Nova Regra Atualizada";

            TaxResultVM<RegraFiscalVM> regraPack = await nFeRegrasFiscaisServices.Atualizar(regra.GetFirstData());
            Assert.Equal(TaxEHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task DeletaRegra()
        {
            string jsonData = @"{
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
                ""camposAdicionais"": [
                  {
                    ""campo"": ""CampoAdicionalTexto"",
                    ""tipo"": ""Texto"",
                    ""valor"": ""ValorQualquer""
                  }
                ]
              },
              ""ItemFiscal"": {
                ""NCM"": """"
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
            }";

            var data =  JsonConvert.DeserializeObject<RegraFiscalVM>(jsonData);

            TaxResultVM<RegraFiscalVM> novaRegraCadastrada = await nFeRegrasFiscaisServices.Incluir(data);

            string idRegra = novaRegraCadastrada.GetFirstData().Id;

            TaxResultVM<string> regraPack = await nFeRegrasFiscaisServices.Delete(idRegra);
            Assert.Equal(TaxEHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaRegraPorId()
        {
            await GetData();

            string idRegra = regra.GetFirstData().Id;

            TaxResultVM<RegraFiscalVM> regraPack = await nFeRegrasFiscaisServices.GetById(idRegra);
            Assert.Equal(TaxEHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaTodasRegras()
        {

            TaxResultVM<RegraFiscalVM> regraPack = await nFeRegrasFiscaisServices.GetAll();
            Assert.Equal(TaxEHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task IncluirTodasRegrasPadroes()
        {

            TaxResultVM<string> regraPack = await nFeRegrasFiscaisServices.IncluirRegrasPadroes(
                new OpcoesCargaDeRegrasVM() { 
                    EmiteNotaFiscalDeImportacao = "Não",
                    EmiteNotaFiscalDeProdutosMonofasico = "Não",
                    EmitenteIndustrialOuEquiparado = "Não",
                    EmitenteLucroReal = "Não"}
                );
            Assert.Equal(TaxEHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task ExcluirTodasFormulasPadroes()
        {

            TaxResultVM<string> regraPack = await nFeRegrasFiscaisServices.ExcluirRegrasPadroes();
            Assert.Equal(TaxEHttpStatusCode.OK, regraPack.HttpStatusCode);
        }
    }
}

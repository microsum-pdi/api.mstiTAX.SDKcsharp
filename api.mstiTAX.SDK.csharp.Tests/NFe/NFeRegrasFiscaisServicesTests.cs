using api.mstiTAX.SDK.csharp.Services.NFe;
using Newtonsoft.Json;
using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;

namespace api.mstiTAX.SDK.csharp.Tests.NFe
{
    public class NFeRegrasFiscaisServicesTests: SharedTests
    {
        private NFeRegrasFiscaisServices nFeRegrasFiscaisServices;

        public NFeRegrasFiscaisServicesTests()
        {
            ConfiguraAmbienteSDK();
            nFeRegrasFiscaisServices = new();
        }

        public async Task<RegraFiscalVM> GetData()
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

            var regra = JsonConvert.DeserializeObject<RegraFiscalVM>(jsonData);

            ResultVM<RegraFiscalVM> novaRegraCadastrada = await nFeRegrasFiscaisServices.Incluir(regra);

            return novaRegraCadastrada.GetFirstData();
        }

        [Fact]
        public async Task IncluirRegra()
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

            var data = JsonConvert.DeserializeObject<RegraFiscalVM>(jsonData);

            ResultVM<RegraFiscalVM> regraPack = await nFeRegrasFiscaisServices.Incluir(data);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task DuplicarRegra()
        {
            string idRegra = "";

            //Inserção uma nova Regra
            RegraFiscalVM data = await GetData();

            idRegra = data.Id;
            
            ResultVM<RegraFiscalVM> regraPack = await nFeRegrasFiscaisServices.Duplicar(idRegra);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task AtualizaRegra()
        {
            var data = await GetData();

            data.Descricao = "Nova Regra Atualizada";

            ResultVM<RegraFiscalVM> regraPack = await nFeRegrasFiscaisServices.Atualizar(data);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task DeletaRegra()
        {
            string idRegra = "";

            //Inserção uma nova Regra
            RegraFiscalVM data = await GetData();

            idRegra = data.Id;
            
            ResultVM<string> regraPack = await nFeRegrasFiscaisServices.Delete(idRegra);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaRegraPorId()
        {
            string idRegra = "";

            //Inserção uma nova Regra
            RegraFiscalVM data = await GetData();
            idRegra = data.Id;

            ResultVM<RegraFiscalVM> regraPack = await nFeRegrasFiscaisServices.GetById(idRegra);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaTodasRegras()
        {

            ResultVM<RegraFiscalVM> regraPack = await nFeRegrasFiscaisServices.GetAll();
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task IncluirTodasRegrasPadroes()
        {

            ResultVM<string> regraPack = await nFeRegrasFiscaisServices.IncluirRegrasPadroes();
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task ExcluirTodasFormulasPadroes()
        {

            ResultVM<string> regraPack = await nFeRegrasFiscaisServices.ExcluirRegrasPadroes();
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }
    }
}

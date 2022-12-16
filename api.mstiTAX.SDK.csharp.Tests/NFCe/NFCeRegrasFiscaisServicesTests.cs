using api.mstiTAX.SDK.csharp.Services.NFCe;
using api.mstiTAX.SDK.csharp.Enums;
using Newtonsoft.Json;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;

namespace api.mstiTAX.SDK.csharp.Tests.NFCe
{
    public class NFCeRegrasFiscaisServicesTests: SharedTests
    {
        private NFCeRegrasFiscaisServices nFCeRegrasFiscaisServices;

        public NFCeRegrasFiscaisServicesTests()
        {
            ConfiguraAmbienteSDK();
            nFCeRegrasFiscaisServices = new();
        }

        public async Task<RegraFiscalVM> GetData()
        {
            string jsonData = @"{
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

            ResultVM<RegraFiscalVM> regraIncluida = await nFCeRegrasFiscaisServices.Incluir(regra);

            return regraIncluida.GetFirstData();
        }

        [Fact]
        public async Task IncluirRegra()
        {
            string jsonData = @"{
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

            ResultVM<RegraFiscalVM> regraPack = await nFCeRegrasFiscaisServices.Incluir(regra);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task DuplicarRegra()
        {
            string idRegra = "";

            //Inserção uma nova Regra
            RegraFiscalVM data = await GetData();
            idRegra = data.Id;

            ResultVM<RegraFiscalVM> regraPack = await nFCeRegrasFiscaisServices.Duplicar(idRegra);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task AtualizaRegra()
        {
            RegraFiscalVM data = await GetData();
            ResultVM<RegraFiscalVM> regraPack = await nFCeRegrasFiscaisServices.Atualizar(data);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task DeletaRegra()
        {
            string idRegra = "";

            //Inserção uma nova Regra
            RegraFiscalVM data = await GetData();

            idRegra = data.Id;
            
            ResultVM<string> regraPack = await nFCeRegrasFiscaisServices.Delete(idRegra);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaRegraPorId()
        {
            string idRegra = "";

            //Inserção uma nova Regra
            RegraFiscalVM data = await GetData();
            
            idRegra = data.Id;

            ResultVM<RegraFiscalVM> regraPack = await nFCeRegrasFiscaisServices.GetById(idRegra);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaTodasRegras()
        {

            ResultVM<RegraFiscalVM> regraPack = await nFCeRegrasFiscaisServices.GetAll();
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task IncluirTodasRegrasPadroes()
        {

            ResultVM<string> regraPack = await nFCeRegrasFiscaisServices.IncluirRegrasPadroes();
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task ExcluirTodasFormulasPadroes()
        {

            ResultVM<string> regraPack = await nFCeRegrasFiscaisServices.ExcluirRegrasPadroes();
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }
    }
}

using api.mstiTAX.SDK.csharp.Services.Config.ViewModels.Input;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.NFCe;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Services.NFe;
using api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input;
using api.mstiTAX.SDKcsharp.ViewModels;
using Newtonsoft.Json;
using api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Output;
using System.Drawing;

namespace api.mstiTAX.SDK.csharp.Tests.NFCe
{
    public class NFCeRegrasFiscaisServicesTests
    {
        private NFCeRegrasFiscaisServices nFCeRegrasFiscaisServices;
        private readonly IMapper _mapper;

        public NFCeRegrasFiscaisServicesTests()
        {
            _ = ConfigAmbienteSDKServices.ConfiguraAmbiente(
              new ConfigAmbienteSDK("E4696408AE3810EE66C261AAD9C47B4EC27037186A693665B724518908986853", "https://localhost:5001"));
            nFCeRegrasFiscaisServices = new NFCeRegrasFiscaisServices(_mapper);
        }

        public static RegraFiscalVM GetData()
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

            return regra;
        }

        [Fact]
        public async Task IncluirRegra()
        {
            RegraFiscalVM data = GetData();
            ResultVM<RegraFiscalVM> regraPack = await nFCeRegrasFiscaisServices.Incluir(data);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task DuplicarRegra()
        {

            ResultVM<RegraFiscalVM> regraPack = await nFCeRegrasFiscaisServices.Duplicar("639720c5bc46190219bd76ee");
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task AtualizaRegra()
        {
            RegraFiscalVM data = GetData();
            ResultVM<RegraFiscalVM> regraPack = await nFCeRegrasFiscaisServices.Atualizar(data);
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task DeletaRegra()
        {

            ResultVM<string> regraPack = await nFCeRegrasFiscaisServices.Delete("63937995c0790bfe34431ca4");
            Assert.Equal(EHttpStatusCode.OK, regraPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaRegraPorId()
        {
            ResultVM<RegraFiscalVM> regraPack = await nFCeRegrasFiscaisServices.GetById("639720c5bc46190219bd76ef");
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

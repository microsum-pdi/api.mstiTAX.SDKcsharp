using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.Config.ViewModels.Input;
using api.mstiTAX.SDK.csharp.Services.NFCe;
using api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input;
using api.mstiTAX.SDKcsharp.ViewModels;
using AutoMapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Tests.NFCe
{
    public class NFCeImpostosServicesTests
    {
        private NFCeImpostosServices nFCeImpostosServices;
        private readonly IMapper _mapper;

        public NFCeImpostosServicesTests()
        {
            _ = ConfigAmbienteSDKServices.ConfiguraAmbiente(
               new ConfigAmbienteSDK("E4696408AE3810EE66C261AAD9C47B4EC27037186A693665B724518908986853", "https://localhost:5001"));
            nFCeImpostosServices = new NFCeImpostosServices(_mapper);
        }

        public static OperacaoComercialVM GetData()
        {
            string jsonData = @"{
              ""cenarioFiscal"": {
                ""emitente"": {
                  ""uf"": ""GO"",
                  ""contribuinteICMS"": ""Sim"",
                  ""regimeTributario"": 1,
                  ""lucroRealNaoCumulativo"": ""Não"",
                  ""lucroRealCumulativo"": ""Não"",
                  ""industrialOuEquiparado"": ""Não"",
                  ""indIEDest"": 1,
                  ""pCredSN"": 3.5,
                  ""camposAdicionais"": [
                    {
                      ""campo"": ""CampoAdicionalTexto"",
                      ""tipo"": 0,
                      ""valor"": 10
                    }
                  ]
                },
                ""destinatario"": {
                  ""uf"": ""GO"",
                  ""contribuinteICMS"": ""Sim"",
                  ""regimeTributario"": 3,
                  ""indIEDest"": 1,
                  ""pCredSN"": 0,
                  ""camposAdicionais"": [
                    {
                      ""campo"": ""CampoAdicionalTexto"",
                      ""tipo"": 1,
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
                    ""tipo"": 1,
                    ""valor"": ""ValorQualquer""
                  }
                ]
              },
              ""itens"": [
                {
                  ""item"": 1,
                  ""codigo"": ""1000000"",
                  ""origem"": 0,
                  ""ncm"": ""22083010"",
                  ""quantidade"": 3,
                  ""valorUnitario"": 10.9,
                  ""seguro"": 10,
                  ""frete"": 15,
                  ""despesas"": 20,
                  ""despesasAduaneiras"": 0,
                  ""CNPJProdutor"": """",
                  ""CodigoSeloIPI"": """",
                  ""QuantidadeSeloIPI"": """",
                  ""desconto"": 5,
                  ""pauta"": 0,
                  ""MVA"": 0,
                  ""camposAdicionais"": [
                    {
                            ""campo"": ""CodigoGrupo"",
                      ""tipo"": 1,
                      ""valor"": ""G_123""
                    }
                  ]
                },
                {
                  ""item"": 2,
                  ""codigo"": ""1000000"",
                  ""origem"": 0,
                  ""ncm"": ""22083010"",
                  ""quantidade"": 4,
                  ""valorUnitario"": 55.9,
                  ""seguro"": 11,
                  ""frete"": 16,
                  ""despesas"": 21,
                  ""despesasAduaneiras"": 0,
                  ""CNPJProdutor"": """",
                  ""CodigoSeloIPI"": """",
                  ""QuantidadeSeloIPI"": """",
                  ""desconto"": 6,
                  ""pauta"": 0,
                  ""MVA"": 0,
                  ""camposAdicionais"": [
                    {
                      ""campo"": ""CodigoGrupo"",
                      ""tipo"": 1,
                      ""valor"": ""G_123""
                    }
                  ]
                }
              ]
            }";

            var opr = JsonConvert.DeserializeObject<OperacaoComercialVM>(jsonData);

            return opr;
        }

        [Fact]
        public async Task CalculaImpostosDaNFCe()
        {
            var operacaoComercial = GetData();

            ResultVM<AplicarRegrasFiscaisRespostaVM> regrasAplicadas = await nFCeImpostosServices.CalcularImpostos(operacaoComercial);
            Assert.Equal(EHttpStatusCode.OK, regrasAplicadas.HttpStatusCode);
        }
    }
}

using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Services.Config.ViewModels.Input;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input;
using api.mstiTAX.SDKcsharp.ViewModels;
using AutoMapper;
using Newtonsoft.Json;
using api.mstiTAX.SDK.csharp.Services.NFe;
using System.Drawing;
using System.IO;

namespace api.mstiTAX.SDK.csharp.Tests.NFe
{
    public class NFeImpostosServicesTests
    {
        private NFeImpostosServices nFeImpostosServices;
        private readonly IMapper _mapper;

        public NFeImpostosServicesTests()
        {
            _ = ConfigAmbienteSDKServices.ConfiguraAmbiente(
               new ConfigAmbienteSDK("E4696408AE3810EE66C261AAD9C47B4EC27037186A693665B724518908986853", "https://localhost:5001"));
            nFeImpostosServices = new NFeImpostosServices(_mapper);
        }

        public static OperacaoComercialVM GetData()
        {
            string jsonData = @"{
              cenarioFiscal: {
                emitente: {
                  uf: 'GO',
                  contribuinteICMS: 'Sim',
                  regimeTributario: 1,
                  lucroRealNaoCumulativo: 'Não',
                  lucroRealCumulativo: 'Não',
                  industrialOuEquiparado: 'Não',
                  indIEDest: 1,
                  pCredSN: 3.5,
                  camposAdicionais: [
                    {
                      campo: 'CampoAdicionalTexto',
                      tipo: 0,
                      valor: 10
                    }
                  ]
                },
                destinatario: {
                  uf: 'GO',
                  contribuinteICMS: 'Sim',
                  regimeTributario: 3,
	              lucroRealNaoCumulativo: 'Não',
                  lucroRealCumulativo: 'Não',
                  industrialOuEquiparado: 'Não',
                  indIEDest: 1,
                  pCredSN: 0,
                  camposAdicionais: [
                    {
                      campo: 'CampoAdicionalTexto',
                      tipo: 1,
                      valor: 'ValorQualquer'
                    }
                  ]
                },
                finNFe: 1,
                destinacao: 1,
                localDestinacao: 1,
                operacao: 1,
                operacaoInternacional: 'Não',
                camposAdicionais: [
                  {
                    campo: 'CampoAdicionalTexto',
                    tipo: 1,
                    valor: 'ValorQualquer'
                  }
                ]
              },
              itens: [
                {
                  item: 1,
                  codigo: '1000000',
                  origem: 0,
                  ncm: '22083010',
                  quantidade: 3,
                  valorUnitario: 10.9,
                  seguro: 10,
                  frete: 15,
                  despesas: 20,
                  despesasAduaneiras: 0,
                  CNPJProdutor: '',
                  CodigoSeloIPI: '',
                  QuantidadeSeloIPI: '',
                  desconto: 5,
                  pauta: 0,
                  FCP: 0,
                  camposAdicionais: [
                    {
                      campo: 'CodigoGrupo',
                      tipo: 1,
                      valor: 'G_123'
                    }
                  ]
                },
                {
                  item: 2,
                  codigo: '1000000',
                  origem: 0,
                  ncm: '22083010',
                  quantidade: 4,
                  valorUnitario: 55.9,
                  seguro: 11,
                  frete: 16,
                  despesas: 21,
                  despesasAduaneiras: 0,
                  CNPJProdutor: '',
                  CodigoSeloIPI: '',
                  QuantidadeSeloIPI: '',
                  desconto: 6,
                  pauta: 0,
                  FCP: 0,
                  camposAdicionais: [
                    {
                      campo: 'CodigoGrupo',
                      tipo: 1,
                      valor: 'G_123'
                    }
                  ]
                }
              ]
            }";
            string teste = @"{
                ""cenarioFiscal"": {
                 ""emitente"": {
                   ""uf"": ""GO"",
                   ""contribuinteICMS"": ""Sim"",
                   ""regimeTributario"": 3,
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
                   ""uf"": ""SP"",
                   ""contribuinteICMS"": ""Não"",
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
                 ""destinacao"": 2,
                 ""localDestinacao"": 2,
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
                   ""valorUnitario"": 10.90,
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
                   ""valorUnitario"": 55.90,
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
                 }
                ]
                }";
            var opr = JsonConvert.DeserializeObject<OperacaoComercialVM>(teste);

            return opr;
        }

        [Fact]
        public async Task CalculaImpostosDaNFe()
        {
            var operacaoComercial = GetData();

            ResultVM<AplicarRegrasFiscaisRespostaVM> regrasAplicadas = await nFeImpostosServices.CalcularImpostos(operacaoComercial);
            Assert.Equal(EHttpStatusCode.OK, regrasAplicadas.HttpStatusCode);
        }
    }
}

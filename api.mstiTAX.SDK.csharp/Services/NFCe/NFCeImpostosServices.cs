using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Helpers;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input;
using api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Output;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDKcsharp.ViewModels;
using AutoMapper;
using MessagePack;

namespace api.mstiTAX.SDK.csharp.Services.NFCe
{
    public class NFCeImpostosServices: GenericServices
    {
        private readonly IMapper _mapper;

        public NFCeImpostosServices(IMapper mapper)
        {
            _mapper = MapeamentoProfile.GetMapper();
        }

        public async Task<ResultVM<AplicarRegrasFiscaisRespostaVM>> CalcularImpostos(OperacaoComercialVM operacaoComercial)
        {
            OperacaoComercialMP operacaoPack = _mapper.Map<OperacaoComercialVM, OperacaoComercialMP>(operacaoComercial);

            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/nfce/impostos";

            ResultVMPack<AplicarRegrasFiscaisRespostaMP> resultPack = new();
            ResultVM<AplicarRegrasFiscaisRespostaVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPost(operacaoPack, url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Falha ao calcular impostos da NFC-e");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<AplicarRegrasFiscaisRespostaMP>>(resposta);
                }

                List<AplicarRegrasFiscaisRespostaVM> aplicarRegrasPack = new();

                if (resultPack != null)
                {
                    for (int i = 0; i < resultPack.Data.Count; i++)
                    {
                        AplicarRegrasFiscaisRespostaVM aplicarRegraPack = _mapper.Map<AplicarRegrasFiscaisRespostaMP, AplicarRegrasFiscaisRespostaVM>(resultPack.Data[i]);
                        aplicarRegrasPack.Add(aplicarRegraPack);
                    }
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithDatas(aplicarRegrasPack);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao calcular impostos da NFC-e." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}

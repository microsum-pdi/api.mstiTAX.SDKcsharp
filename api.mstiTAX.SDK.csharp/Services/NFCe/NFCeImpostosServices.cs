using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.Services.NFCe
{
    public class NFCeImpostosServices: GenericServices
    {

        public async Task<ResultVM<AplicarRegrasFiscaisRespostaVM>> CalcularImpostos(OperacaoComercialVM operacaoComercial)
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/nfce/impostos";

            ResultVM<AplicarRegrasFiscaisRespostaVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPost(operacaoComercial, url);

                var resposta = JsonConvert.DeserializeObject<ResultVM<AplicarRegrasFiscaisRespostaVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Falha ao calcular impostos da NFC-e");
                }
                else
                {
                    result = resposta;
                }

                return result;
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

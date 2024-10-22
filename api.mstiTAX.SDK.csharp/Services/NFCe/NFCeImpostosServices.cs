using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.NFCe
{
    public class NFCeImpostosServices: GenericServices, INFCeImpostosServices
    {

        private ConfigAmbienteSDK configAmbienteSDK;

        public NFCeImpostosServices(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }

        /// <summary>
        /// Efetua os cálculos dos impostos da NFC-e.
        /// </summary>
        /// <param name="operacaoComercial"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<AplicarRegrasFiscaisRespostaVM>> CalcularImpostos(OperacaoComercialVM operacaoComercial)
        {
            string url = configAmbienteSDK.URL + "/api/nfce/impostos";

            TaxResultVM<AplicarRegrasFiscaisRespostaVM> result = new TaxResultVM<AplicarRegrasFiscaisRespostaVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPost(operacaoComercial, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<AplicarRegrasFiscaisRespostaVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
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
                DetalheErro += "Erro ao calcular impostos da NFC-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}

using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces.NFe;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.NFe
{
    public class NFeImpostosServices : GenericServices, INFeImpostosServices
    {
        private ConfigAmbienteSDK configAmbienteSDK;

        public NFeImpostosServices(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }

        /// <summary>
        /// Efetua cálculo de impostos da NF-e.
        /// </summary>
        /// <param name="operacaoComercial"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<AplicarRegrasFiscaisRespostaVM>> CalcularImpostos(OperacaoComercialVM operacaoComercial)
        {
            string url = $"{configAmbienteSDK.URL}/tax/api/nfe/impostos";
            TaxResultVM<AplicarRegrasFiscaisRespostaVM> result = new TaxResultVM<AplicarRegrasFiscaisRespostaVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPost(operacaoComercial, url);
                var resposta = JsonConvert.DeserializeObject<TaxResultVM<AplicarRegrasFiscaisRespostaVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Falha ao calcular impostos da NF-e");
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
                DetalheErro += "Erro ao calcular impostos da NF-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
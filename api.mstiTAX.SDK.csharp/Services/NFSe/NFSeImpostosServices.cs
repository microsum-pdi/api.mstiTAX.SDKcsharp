using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.NFSe;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.NFSe
{
    public class NFSeImpostosServices : GenericServices, INFSeImpostosServices
    {
        private ConfigAmbienteSDK configAmbienteSDK;

        public NFSeImpostosServices(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }
        /// <summary>
        /// Efetua os cálculos dos impostos da NFC-e.
        /// </summary>
        /// <param name="operacaoComercial"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<AplicarRegrasFiscaisNFSeRespostaVM>> CalcularImpostos(OperacaoComercialNFSeVM operacaoComercial)
        {
            string url = configAmbienteSDK.URL + "/tax/api/nfse/impostos";

            TaxResultVM<AplicarRegrasFiscaisNFSeRespostaVM> result = new TaxResultVM<AplicarRegrasFiscaisNFSeRespostaVM>();

            try
            {
                //url = "https://localhost:7001/api/nfse/impostos";
                HttpResponseMessage response = await ExecutaPost(operacaoComercial, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<AplicarRegrasFiscaisNFSeRespostaVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Falha ao calcular impostos da NFS-e");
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
                DetalheErro += "Erro ao calcular impostos da NFS-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.HealthCheck
{
    public class HealthCheckServices : GenericServices, IHealthCheckServices
    {
        public ConfigAmbienteSDK _configAmbienteSDK { get; private set; }

        public HealthCheckServices(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            _configAmbienteSDK = configAmbienteSDK;
        }

        /// <summary>
        /// Teste de funcionamento da API
        /// </summary>
        public async Task<TaxResultVM<string>> HealthCheck()
        {
            string url = $"{_configAmbienteSDK.URL}/tax/api/health";
            TaxResultVM<string> result = new TaxResultVM<string>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);
                var resposta = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(Enums.TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Não foi possível estabelecer uma conexão com a API com os dados fornecidos.");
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
                DetalheErro += "Erro ao configurar o ambiente para uma conexão com a API.TAX." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.Services.VariaveisFiscais
{
    public class VariaveisFiscaisServices : GenericServices, IVariaveisFiscaisServices
    {
        private readonly ConfigAmbienteSDK _configAmbienteSDK;

        public VariaveisFiscaisServices(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            _configAmbienteSDK = configAmbienteSDK;
        }

        /// <summary>
        /// Variáveis fiscais que podem ser utilizadas nas fórmulas ou expressões das regras tributárias
        /// </summary>
        public async Task<ResultVM<VariaveisFiscaisVM>> ObterVariaveisFiscais()
        {
            string url = $"{_configAmbienteSDK.URL}/api/variaveisfiscais";
            ResultVM<VariaveisFiscaisVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);
                var resposta = JsonConvert.DeserializeObject<ResultVM<VariaveisFiscaisVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(Enums.EHttpStatusCode.BadRequest)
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
                DetalheErro += "Erro ao configurar o ambiente para uma conexão com a API.TAX." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
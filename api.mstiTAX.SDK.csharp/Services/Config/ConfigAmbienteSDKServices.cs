using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Services.Config.ViewModels.Input;
using api.mstiTAX.SDKcsharp.ViewModels;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace api.mstiTAX.SDK.csharp.Services.Config
{
    public static class ConfigAmbienteSDKServices
    {
        public static ConfigAmbienteSDK configAmbienteSDK {get;private set;}

        public static async Task<ResultVM<string>> ConfiguraAmbiente(ConfigAmbienteSDK config)
        {
            config.Token ??= "E4696408AE3810EE66C261AAD9C47B4EC27037186A693665B724518908986853";
            config.URL ??= "http://192.168.1.250:9204/api.mstiTAX";

            configAmbienteSDK = config;

            return await TestaConfiguracao();
        }

        private static async Task<ResultVM<string>> TestaConfiguracao()
        {
            string url = configAmbienteSDK.URL + "/api/health";

            ResultVM<string> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<ResultVM<string>>(await response.Content.ReadAsStringAsync());

                if(resposta == null)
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
            catch(Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao configurar o ambiente para uma conexão com a API.TAX." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        private static async Task<HttpResponseMessage> ExecutaGet(string url)
        {
            HttpClient httpClient = new();
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.AddXApiKey(ConfigAmbienteSDKServices.configAmbienteSDK.Token);

            HttpResponseMessage response = await httpClient.GetAsync(url);
            return response;
        }
    }
}

using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Services.Config;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace api.mstiTAX.SDK.csharp.Services
{
    public class GenericServices
    {
        public readonly HttpClient httpClient;

        public GenericServices()
        {
            IServiceCollection services = new ServiceCollection();

            services.AddHttpClient();

            var serviceProvider = services.BuildServiceProvider();

            var HttpClientFactory = serviceProvider.GetService<IHttpClientFactory>();

            httpClient = HttpClientFactory.CreateClient();
        }

        protected async Task<HttpResponseMessage> ExecutaPut<T>(T dados, string url)
        {
            VerificaConfiguracaoAmbiente();
            var request = new HttpRequestMessage(new HttpMethod("PUT"), url);
            request.Headers.TryAddWithoutValidation("x-api-key", ConfigAmbienteSDKServices.configAmbienteSDK.Token);
            request.Content = new StringContent(JsonConvert.SerializeObject(dados));
            request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");

            HttpResponseMessage response = await httpClient.SendAsync(request);
            return response;
        }


        protected async Task<HttpResponseMessage> ExecutaPost<T>(T dados, string url)
        {
            VerificaConfiguracaoAmbiente();
            var request = new HttpRequestMessage(new HttpMethod("POST"), url);
            request.Headers.TryAddWithoutValidation("x-api-key", ConfigAmbienteSDKServices.configAmbienteSDK.Token);
            request.Content = new StringContent(JsonConvert.SerializeObject(dados));
            request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");

            HttpResponseMessage response = await httpClient.SendAsync(request);
            return response;
        }

        protected async Task<HttpResponseMessage> ExecutaGet(string url)
        {
            VerificaConfiguracaoAmbiente();
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.AddXApiKey(ConfigAmbienteSDKServices.configAmbienteSDK.Token);

            HttpResponseMessage response = await httpClient.GetAsync(url);
            return response;
        }

        protected async Task<HttpResponseMessage> ExecutaDelete(string url)
        {
            VerificaConfiguracaoAmbiente();
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.AddXApiKey(ConfigAmbienteSDKServices.configAmbienteSDK.Token);

            HttpResponseMessage response = await httpClient.DeleteAsync(url);
            return response;
        }

        private void VerificaConfiguracaoAmbiente()
        {
            if(
                ConfigAmbienteSDKServices.configAmbienteSDK == null || 
                string.IsNullOrEmpty(ConfigAmbienteSDKServices.configAmbienteSDK?.Token) ||
                string.IsNullOrEmpty(ConfigAmbienteSDKServices.configAmbienteSDK?.URL))
            {
                throw new Exception("Necessário executar a configuração do ambiente (ConfigAmbienteSDKServices.ConfigurarAmbiente(new ConfigAmbienteSDK())), antes de comunicar com a API ami.TAX.");
            }
        }
    }
}

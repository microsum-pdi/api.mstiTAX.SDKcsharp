using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Services.Config;
using MessagePack;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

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
            var request = new HttpRequestMessage(new HttpMethod("PUT"), url);

            request.Headers.TryAddWithoutValidation("x-api-key", ConfigAmbienteSDKServices.configAmbienteSDK.Token);
            request.Content = new ByteArrayContent(MessagePackSerializer.Serialize(dados));
            request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/x-msgpack");

            HttpResponseMessage response = await httpClient.SendAsync(request);
            return response;
        }


        protected async Task<HttpResponseMessage> ExecutaPost<T>(T dados, string url)
        {
            var request = new HttpRequestMessage(new HttpMethod("POST"), url);

            request.Headers.TryAddWithoutValidation("x-api-key", ConfigAmbienteSDKServices.configAmbienteSDK.Token);
            request.Content = new ByteArrayContent(MessagePackSerializer.Serialize(dados));
            request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/x-msgpack");

            HttpResponseMessage response = await httpClient.SendAsync(request);
            return response;
        }

        protected async Task<HttpResponseMessage> ExecutaGet(string url)
        {
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-msgpack"));
            httpClient.AddXApiKey(ConfigAmbienteSDKServices.configAmbienteSDK.Token);

            HttpResponseMessage response = await httpClient.GetAsync(url);
            return response;
        }

        protected async Task<HttpResponseMessage> ExecutaDelete(string url)
        {
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-msgpack"));
            httpClient.AddXApiKey(ConfigAmbienteSDKServices.configAmbienteSDK.Token);

            HttpResponseMessage response = await httpClient.DeleteAsync(url);
            return response;
        }
    }
}

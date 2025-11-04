using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Exportar;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.ExportarImportarFormulasERegras
{
    public class ExportarImportarServicos : GenericServices, IExportarImportarServicos
    {
        private ConfigAmbienteSDK configAmbienteSDK;

        public ExportarImportarServicos(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }

        public async Task<TaxResultVM<string>> Exportar(ExportacaoPayloadVM payload)
        {
            string url = configAmbienteSDK.URL + "/api/tax/exportar-regras-e-formulas";
 
            try
            {
                HttpResponseMessage response = await ExecutaPost(payload, url);
 
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    return new TaxResultVM<string>().WithData(jsonString);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new TaxResultVM<string>()
                        .WithStatusCode((TaxEHttpStatusCode)(int)response.StatusCode)
                        .WithMessage($"Erro ao exportar regras e fórmulas: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao exportar regras e fórmulas." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<TaxResultVM<string>> Importar(IFormFile fileStream)
        {
            string url = configAmbienteSDK.URL + "/api/tax/importar-regras-e-formulas";

            try
            {
                using (MultipartFormDataContent form = new MultipartFormDataContent())
                {
                    form.Add(new StreamContent(fileStream.OpenReadStream())
                    {
                        Headers = { ContentLength = fileStream.Length, ContentType = new MediaTypeHeaderValue(fileStream.ContentType) }

                    }, "ArquivoDeRegrasEFormulas", "ArquivoDeRegrasEFormulas");

                    HttpResponseMessage response = await ExecutaPostMultiPartFormAsync(url, form);

                    TaxResultVM<string> resultado = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                    return resultado;
                }
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao importar regras e fórmulas via IFormFile." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}

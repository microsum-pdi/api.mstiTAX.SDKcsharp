using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels;
using Newtonsoft.Json;
using api.mstiTAX.SDK.csharp.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;

namespace api.mstiTAX.SDK.csharp.Services.IBPT
{
    public class IBPTServices : GenericServices, IIBPTServices
    {
        private ConfigAmbienteSDK configAmbienteSDK;

        public IBPTServices(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }

        /// <summary>
        /// Atualiza a tabela IBPT com alíquotas dos tributos aproximados
        /// <para></para> 
        /// 
        /// Atenção! Totos os registros salvos na collection "RegistrosIBPT" serão excluídos antes de incluir os novos dados
        /// </summary>        
        /// <param name="ArquivoCSV">Arquivo .csv com alíquotas dos tributos</param>
        /// <returns></returns>
        public async Task<TaxResultVM<string>> AtualizaTabelaIBPT(IFormFile ArquivoCSV)
        {
            string url = configAmbienteSDK.URL + "/api/acessorios/ibpt/atualizartabela";

            TaxResultVM<string> result = new();

            try
            {
                using MultipartFormDataContent form = new();

                form.Add(new StreamContent(ArquivoCSV.OpenReadStream())
                {
                    Headers = { ContentLength = ArquivoCSV.Length, ContentType = new MediaTypeHeaderValue(ArquivoCSV.ContentType) }

                }, "CertificadoDigital", "CertificadoDigital");

                HttpResponseMessage response = await ExecutaPostMultiPartFormAsyncPostMultiPartFormAsync(url, form);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao atualizar tabela IBPT.");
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
                DetalheErro += "Erro ao atualizar tabela IBPT." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}

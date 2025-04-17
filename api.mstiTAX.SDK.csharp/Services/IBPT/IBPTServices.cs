using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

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
            string url = configAmbienteSDK.URL + "/api/tax/acessorios/ibpt/atualizartabela";

            try
            {
                using (MultipartFormDataContent form = new MultipartFormDataContent())
                {
                    form.Add(new StreamContent(ArquivoCSV.OpenReadStream())
                    {
                        Headers = { ContentLength = ArquivoCSV.Length, ContentType = new MediaTypeHeaderValue(ArquivoCSV.ContentType) }

                    }, "ArquivoCSV", "ArquivoCSV");

                    HttpResponseMessage response = await ExecutaPostMultiPartFormAsync(url, form);

                    TaxResultVM<string> resultado = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                    return resultado;
                }
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao atualizar tabela IBPT via IFormFile." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Atualiza a tabela IBPT com alíquotas dos tributos aproximados a partir de um arquivo CSV recebido via array de bytes.
        /// </summary>
        /// <param name="conteudoArquivo"></param>
        /// <returns>O resultado da atualização da tabela IBPT.</returns>
        public async Task<TaxResultVM<string>> AtualizaTabelaIBPT(byte[] conteudoArquivo)
        {
            string url = configAmbienteSDK.URL + "/api/tax/acessorios/ibpt/atualizartabela/bytearray";
            try
            {
                HttpResponseMessage response = await ExecutaPost(conteudoArquivo, url);

                TaxResultVM<string> resultado = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                return resultado;
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao atualizar tabela IBPT via array de bytes." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
